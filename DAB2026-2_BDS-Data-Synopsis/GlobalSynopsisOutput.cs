using System.Globalization;

namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed class GlobalSynopsisOutput : IDisposable
    {
        private readonly TextFileOutput markdownOutput;
        private readonly StreamWriter csvOutput;
        private readonly TextFileOutput textOutput;
        private readonly FlowSynopsisParameters parameters;
        private readonly List<GlobalEvaluationOutputData> evaluations = [];
        private bool completed;

        public string OutputFolder { get; private set; }
        private string markdownFilePath;
        private string csvFilePath;
        private string textFilePath;


        public GlobalSynopsisOutput(FlowSynopsisParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            this.parameters = parameters;

            string executionTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            OutputFolder = Path.Combine(@$"output\{executionTimestamp}_{parameters}");
            markdownFilePath = Path.Combine(OutputFolder, $"results_{parameters}_{executionTimestamp}.md");
            csvFilePath = Path.Combine(OutputFolder, $"results_{parameters}_{executionTimestamp}.csv");
            textFilePath = Path.Combine(OutputFolder, $"results_{parameters}_{executionTimestamp}.txt");

            markdownOutput = new TextFileOutput(markdownFilePath, append: false, addTimestamp: false);
            csvOutput = new StreamWriter(csvFilePath, append: false);
            textOutput = new TextFileOutput(textFilePath, append: false, addTimestamp: false);

            WriteCsvHeader();
            markdownOutput.WriteLine("# Resumo global da execução");
            textOutput.WriteLine("Resumo global da execução");
            textOutput.WriteLine(parameters.ToString());
            textOutput.WriteLine("");
            textOutput.WriteLine($"Início: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            textOutput.WriteLine("");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine($"**Início:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            markdownOutput.WriteLine("");
        }

        

        public void WriteEvaluation(GlobalEvaluationOutputData evaluation)
        {
            ArgumentNullException.ThrowIfNull(evaluation);

            evaluations.Add(evaluation);
            WriteMarkdownEvaluation(evaluation);
            WriteCsvEvaluation(evaluation);
            WriteTextEvaluation(evaluation);
        }

        public void Complete()
        {
            if (completed)
            {
                return;
            }

            WriteMarkdownCharts();
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine($"**Fim:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            textOutput.WriteLine("");
            textOutput.WriteLine($"Fim: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Global Markdown results written to: {Path.GetFullPath(markdownFilePath)}");
            Console.WriteLine($"Global CSV results written to: {Path.GetFullPath(csvFilePath)}");
            Console.WriteLine($"Global text results written to: {Path.GetFullPath(textFilePath)}");
            completed = true;
        }

        public void Dispose()
        {
            try
            {
                csvOutput.Dispose();
            }
            finally
            {
                try
                {
                    textOutput.Dispose();
                }
                finally
                {
                    markdownOutput.Dispose();
                }
            }
        }

        private void WriteMarkdownCharts()
        {
            if (evaluations.Count == 0)
            {
                return;
            }

            markdownOutput.WriteLine("## Gráficos das combinações avaliadas");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine($"Tamanho do fluxo: {parameters.FlowSize}; valor máximo: {parameters.MaxValue}.");
            markdownOutput.WriteLine("Nos gráficos, cada combinação aparece para Reservoir Sampling (RS), Count-Min Sketch (CMS) e Learned Count-Min Sketch (LCMS).");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine("| ID | Distribuição | Picos | Desvio padrão | Profundidade CMS | Largura CMS | Candidatos LCMS | Amostra RS |");
            markdownOutput.WriteLine("|---|---|---:|---:|---:|---:|---:|---:|");

            for (int i = 0; i < evaluations.Count; i++)
            {
                GlobalEvaluationOutputData evaluation = evaluations[i];
                markdownOutput.WriteLine($"| C{i + 1} | {evaluation.DistributionName} | {evaluation.Peaks} | {evaluation.StandardDeviation.ToString("F2", CultureInfo.InvariantCulture)} | {evaluation.CmsDepth} | {evaluation.CmsWidth} | {evaluation.CandidateCapacity} | {evaluation.ReservoirSampleSize} |");
            }

            markdownOutput.WriteLine("");
            WriteMarkdownChart("Erro percentual", "Erro (%)", result => result.ErrorPercentage);
            WriteMarkdownChart("Tempo de processamento", "Tempo (ms)", result => result.ElapsedMilliseconds);
            WriteMarkdownChart("Vazão", "Itens por segundo", result => result.ThroughputItemsPerSecond);
        }

        private void WriteMarkdownChart(string title, string axisLabel, Func<PerformanceEvaluationResult, double> metric)
        {
            string[] algorithmCodes = ["RS", "CMS", "LCMS"];
            List<string> labels = [];
            List<double> values = [];

            for (int i = 0; i < evaluations.Count; i++)
            {
                GlobalEvaluationOutputData evaluation = evaluations[i];
                PerformanceEvaluationResult[] results =
                [
                    evaluation.ReservoirSampling,
                    evaluation.CountMinSketch,
                    evaluation.LearnedCountMinSketch
                ];

                for (int algorithmIndex = 0; algorithmIndex < results.Length; algorithmIndex++)
                {
                    labels.Add($"C{i + 1}_{algorithmCodes[algorithmIndex]}");
                    values.Add(metric(results[algorithmIndex]));
                }
            }

            double maximum = values.Max();
            double axisMaximum = Math.Max(1, Math.Ceiling(maximum * 1.1));

            markdownOutput.WriteLine($"### {title}");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine("```mermaid");
            markdownOutput.WriteLine("xychart-beta");
            markdownOutput.WriteLine($"    title \"{title}\"");
            markdownOutput.WriteLine($"    x-axis [{string.Join(", ", labels)}]");
            markdownOutput.WriteLine($"    y-axis \"{axisLabel}\" 0 --> {axisMaximum.ToString("0.##", CultureInfo.InvariantCulture)}");
            markdownOutput.WriteLine($"    bar [{string.Join(", ", values.Select(value => value.ToString("0.##", CultureInfo.InvariantCulture)))}]");
            markdownOutput.WriteLine("```");
            markdownOutput.WriteLine("");
        }

        private void WriteTextEvaluation(GlobalEvaluationOutputData evaluation)
        {
            textOutput.WriteLine($"Parâmetros FLuxo: Tamanho: {evaluation.FlowSize}, Valor máximo: {evaluation.MaxValue}");
            textOutput.Write($"Distribuição: {evaluation.DistributionName}");
            textOutput.WriteLine(evaluation.DistributionName == "BellCurve" ? $" Picos: {evaluation.Peaks}  Desvio padrão: {evaluation.StandardDeviation:F2}" : "");
            textOutput.WriteLine("Parâmetros Orçamento de Memória:");
            textOutput.WriteLine($" - {evaluation.CmsDepth:D2} / {evaluation.CmsWidth:D4} / {evaluation.CandidateCapacity:D4} / {evaluation.ReservoirSampleSize:D8}, (CMS: Profundidade, Largura; LCMS: Capacidade de candidatos; RS: Tamanho)");
            textOutput.WriteLine("Avaliações:");
            textOutput.WriteLine("Algoritmo\tErro (%)\tTempo (ms)\tVazão (itens/s)");
            WriteTextResult(evaluation.ReservoirSampling);
            WriteTextResult(evaluation.CountMinSketch);
            WriteTextResult(evaluation.LearnedCountMinSketch);
            textOutput.WriteLine("");
        }

        private void WriteTextResult(PerformanceEvaluationResult result)
        {
            textOutput.WriteLine($"{result.AlgorithmName.Substring(0, 15)}\t{result.ErrorPercentage:F2}\t{result.ElapsedMilliseconds:F2}\t{result.ThroughputItemsPerSecond:F0}");
        }

        private void WriteMarkdownEvaluation(GlobalEvaluationOutputData evaluation)
        {
            markdownOutput.WriteLine($"## {evaluation.DistributionName} - {evaluation.Peaks} picos");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine("### Parâmetros");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine("| Parâmetro | Valor |");
            markdownOutput.WriteLine("|---|---:|");
            markdownOutput.WriteLine($"| Tamanho do fluxo | {evaluation.FlowSize} |");
            markdownOutput.WriteLine($"| Valor máximo | {evaluation.MaxValue} |");
            markdownOutput.WriteLine($"| Picos | {evaluation.Peaks} |");
            markdownOutput.WriteLine($"| Desvio padrão | {evaluation.StandardDeviation:F2} |");
            markdownOutput.WriteLine($"| Profundidade CMS | {evaluation.CmsDepth} |");
            markdownOutput.WriteLine($"| Largura CMS | {evaluation.CmsWidth} |");
            markdownOutput.WriteLine($"| Tamanho da amostra | {evaluation.ReservoirSampleSize} |");
            markdownOutput.WriteLine($"| Capacidade de candidatos | {evaluation.CandidateCapacity} |");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine("### Avaliação");
            markdownOutput.WriteLine("");
            markdownOutput.WriteLine("| Algoritmo | Tempo (ms) | Vazão (itens/s) | Erro (%) |");
            markdownOutput.WriteLine("|---|---:|---:|---:|");
            WriteMarkdownResult(evaluation.ReservoirSampling);
            WriteMarkdownResult(evaluation.CountMinSketch);
            WriteMarkdownResult(evaluation.LearnedCountMinSketch);
            markdownOutput.WriteLine("");
        }

        private void WriteMarkdownResult(PerformanceEvaluationResult result)
        {
            markdownOutput.WriteLine($"| {result.AlgorithmName} | {result.ElapsedMilliseconds:F2} | {result.ThroughputItemsPerSecond:F0} | {result.ErrorPercentage:F2} |");
        }

        private void WriteCsvHeader()
        {
            csvOutput.WriteLine("Distribution,FlowSize,MaxValue,Peaks,StandardDeviation,CmsDepth,CmsWidth,ReservoirSampleSize,CandidateCapacity,ReservoirSamplingElapsedMs,ReservoirSamplingThroughputItemsPerSecond,ReservoirSamplingErrorPercentage,CountMinSketchElapsedMs,CountMinSketchThroughputItemsPerSecond,CountMinSketchErrorPercentage,LearnedCountMinSketchElapsedMs,LearnedCountMinSketchThroughputItemsPerSecond,LearnedCountMinSketchErrorPercentage");
        }

        private void WriteCsvEvaluation(GlobalEvaluationOutputData evaluation)
        {
            string[] fields =
            [
                evaluation.DistributionName,
                evaluation.FlowSize.ToString(CultureInfo.InvariantCulture),
                evaluation.MaxValue.ToString(CultureInfo.InvariantCulture),
                evaluation.Peaks.ToString(CultureInfo.InvariantCulture),
                evaluation.StandardDeviation.ToString(CultureInfo.InvariantCulture),
                evaluation.CmsDepth.ToString(CultureInfo.InvariantCulture),
                evaluation.CmsWidth.ToString(CultureInfo.InvariantCulture),
                evaluation.ReservoirSampleSize.ToString(CultureInfo.InvariantCulture),
                evaluation.CandidateCapacity.ToString(CultureInfo.InvariantCulture),
                evaluation.ReservoirSampling.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture),
                evaluation.ReservoirSampling.ThroughputItemsPerSecond.ToString(CultureInfo.InvariantCulture),
                evaluation.ReservoirSampling.ErrorPercentage.ToString(CultureInfo.InvariantCulture),
                evaluation.CountMinSketch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture),
                evaluation.CountMinSketch.ThroughputItemsPerSecond.ToString(CultureInfo.InvariantCulture),
                evaluation.CountMinSketch.ErrorPercentage.ToString(CultureInfo.InvariantCulture),
                evaluation.LearnedCountMinSketch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture),
                evaluation.LearnedCountMinSketch.ThroughputItemsPerSecond.ToString(CultureInfo.InvariantCulture),
                evaluation.LearnedCountMinSketch.ErrorPercentage.ToString(CultureInfo.InvariantCulture)
            ];

            csvOutput.WriteLine(string.Join(",", fields.Select(EscapeCsvField)));
        }

        private static string EscapeCsvField(string field)
        {
            if (field.IndexOfAny([',', '"', '\r', '\n']) < 0)
            {
                return field;
            }

            return $"\"{field.Replace("\"", "\"\"")}\"";
        }
    }
}
