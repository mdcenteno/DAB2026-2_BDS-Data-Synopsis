using System.Globalization;

namespace DAB2026_2_BDS_Data_Synopsis
{
    internal static class FlowSynopsisTests
    {
        public static void TesteArvore(FlowSynopsisParameters parameters)
        {
            int flowSize = parameters.FlowSize;
            int maxValue = parameters.MaxValue;
            int[] cmsDepths = parameters.CmsDepths;
            int[] cmsWidths = parameters.CmsWidths;
            int[] candidateCapacities = parameters.CandidateCapacities;
            int[] peaks = parameters.Peaks;
            double[] standardDeviations = parameters.StandardDeviations;

            string executionTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string globalOutputFilePath = Path.Combine("output", $"results_f{flowSize}_v{maxValue}_{executionTimestamp}.txt");
            string globalCsvOutputFilePath = Path.Combine("output", $"results_f{flowSize}_v{maxValue}_{executionTimestamp}.csv");

            using TextFileOutput globalOutput = new TextFileOutput(globalOutputFilePath, append: false, addTimestamp: false);
            using StreamWriter globalCsvOutput = new StreamWriter(globalCsvOutputFilePath, append: false);
            WriteGlobalCsvHeader(globalCsvOutput);
            globalOutput.WriteLine("Resumo global da execução");
            globalOutput.WriteLine($"Início: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            globalOutput.WriteLine("");

            var distributions = Enum.GetValues<FlowDistribution>();
            foreach (var distribution in distributions)
            {
                PerformanceEvaluationResults results;
                if (distribution == FlowDistribution.Random)
                {
                    int cmsWidth = cmsWidths[cmsWidths.Length - 1];
                    int cmsDepth = cmsDepths[cmsDepths.Length - 1];
                    int reservoirSampleSize = cmsWidth * cmsDepth;
                    int candidateCapacity = candidateCapacities[candidateCapacities.Length - 1];

                    ReservoirSampling reservoirSampling = new ReservoirSampling(reservoirSampleSize);
                    CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
                    LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);
                    FlowGenerator flowGenerator = new FlowGenerator(maxValue);
                    PerformanceEvaluator performanceEvaluator = new PerformanceEvaluator();

                    results = TestaFluxo(flowSize, maxValue, flowGenerator, performanceEvaluator, 0,
                        cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity, 0,
                        distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutput, globalCsvOutput);

                    if (results.CountMinSketch.ErrorPercentage == 0)
                    {
                        break;
                    }
                }
                else
                {
                    foreach (int peak in peaks)
                    {
                        foreach (double standardDeviation in standardDeviations)
                        {
                            foreach (int cmsWidth in cmsWidths)
                            {
                                foreach (int cmsDepth in cmsDepths)
                                {
                                    int reservoirSampleSize = cmsWidth * cmsDepth;

                                    foreach (int candidateCapacity in candidateCapacities)
                                    {
                                        Console.WriteLine("LCMS Candidate Capacity: " + candidateCapacity);

                                        ReservoirSampling reservoirSampling = new ReservoirSampling(reservoirSampleSize);
                                        CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
                                        LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);
                                        FlowGenerator flowGenerator = new FlowGenerator(maxValue);
                                        PerformanceEvaluator performanceEvaluator = new PerformanceEvaluator();

                                        results = TestaFluxo(flowSize, maxValue, flowGenerator, performanceEvaluator, standardDeviation,
                                            cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity, peak,
                                            distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutput, globalCsvOutput);

                                        if (results.CountMinSketch.ErrorPercentage == 0)
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            globalOutput.WriteLine($"Fim: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Global results written to: {Path.GetFullPath(globalOutputFilePath)}");
            Console.WriteLine($"Global CSV results written to: {Path.GetFullPath(globalCsvOutputFilePath)}");
        }

        public static void TesteInstancia(int flowSize, int maxValue, FlowDistribution distribution, int peaks = 1)
        {
            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
            PerformanceEvaluator performanceEvaluator = new PerformanceEvaluator();
            double standardDeviation = 96.0;
            int cmsDepth = 8;
            int cmsWidth = 1024;
            int reservoirSampleSize = cmsWidth * cmsDepth;
            int candidateCapacity = 1024;

            ReservoirSampling reservoirSampling = new ReservoirSampling(reservoirSampleSize);
            CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
            LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);

            string executionTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string globalOutputFilePath = Path.Combine("output", $"global_results_Instance_{executionTimestamp}.txt");
            string globalCsvOutputFilePath = Path.Combine("output", $"global_results_Instance_{executionTimestamp}.csv");
            using TextFileOutput globalOutput = new TextFileOutput(globalOutputFilePath, append: false, addTimestamp: false);
            using StreamWriter globalCsvOutput = new StreamWriter(globalCsvOutputFilePath, append: false);
            WriteGlobalCsvHeader(globalCsvOutput);
            globalOutput.WriteLine("Resumo global da execução");
            globalOutput.WriteLine($"Início: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            globalOutput.WriteLine("");

            _ = TestaFluxo(flowSize, maxValue, flowGenerator, performanceEvaluator, standardDeviation, cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity, peaks, distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutput, globalCsvOutput);
            globalOutput.WriteLine($"Fim: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Global results written to: {Path.GetFullPath(globalOutputFilePath)}");
            Console.WriteLine($"Global CSV results written to: {Path.GetFullPath(globalCsvOutputFilePath)}");
        }

        private static PerformanceEvaluationResults TestaFluxo(
            int flowSize,
            int maxValue,
            FlowGenerator flowGenerator, PerformanceEvaluator performanceEvaluator,
            double standardDeviation,
            int cmsDepth,
            int cmsWidth,
            int reservoirSampleSize,
            int candidateCapacity,
            int peaks,
            FlowDistribution distribution,
            ReservoirSampling reservoirSampling, CountMinSketch countMinSketch, LearnedCountMinSketch learnedCountMinSketch,
            TextFileOutput globalOutput,
            StreamWriter globalCsvOutput)
        {
            Console.WriteLine($"Flow Distribution: {distribution}");
            Console.WriteLine("Standard Deviation: " + standardDeviation);
            Console.WriteLine("Peaks: " + peaks);
            Console.WriteLine("CMS Depth: " + cmsDepth);
            Console.WriteLine("CMS Width: " + cmsWidth);
            Console.WriteLine("Reservoir Sample Size: " + reservoirSampleSize);
            Console.WriteLine("LCMS Candidate Capacity: " + candidateCapacity);

            string outputFilePath = Path.Combine("output", $"histogram_{GetDistributionName(distribution)}_P_{peaks}_SD_{(int)standardDeviation}_W_{cmsWidth}_D_{cmsDepth}_C_{candidateCapacity}_{DateTime.Now:yyyyMMdd_HHmmss}");
            PerformanceEvaluationResult reservoirEvaluation;
            PerformanceEvaluationResult countMinEvaluation;
            PerformanceEvaluationResult learnedCountMinEvaluation;

            using (TextFileOutput output = new TextFileOutput(outputFilePath))
            {
                output.WriteLine("Parâmetros da execução:");
                output.WriteLine($"Tamanho do fluxo: {flowSize} itens");
                if (distribution == FlowDistribution.BellCurve)
                {
                    output.WriteLine($"Picos aleatórios no fluxo: {peaks}");
                }
                output.WriteLine($"Domínio dos valores: 0 a {maxValue - 1} (maxValue = {maxValue})");
                output.WriteLine($"Distribuição: {GetDistributionName(distribution)}");
                output.WriteLine($"Desvio padrão: {standardDeviation}");
                output.WriteLine($"Tamanho da amostra Reservoir Sampling: {reservoirSampleSize}");
                output.WriteLine($"Count-Min Sketch: profundidade = {cmsDepth}, largura = {cmsWidth}");
                output.WriteLine($"Capacidade de candidatos do Learned Count-Min Sketch: {candidateCapacity}");
                output.WriteLine("");

                for (int l = 0; l < flowSize; l++)
                {
                    int item = distribution switch
                    {
                        FlowDistribution.Random => flowGenerator.GenerateRandom(),
                        FlowDistribution.BellCurve => flowGenerator.GenerateBellCurveWithRandomPeaks(standardDeviation, flowSize, peaks),
                        _ => throw new ArgumentOutOfRangeException(nameof(distribution), distribution, "Distribuição não suportada.")
                    };

                    //inspector.Snapshot(i, output);
                }

                double reservoirScale = flowGenerator.FlowResult.Count
                    / (double)Math.Min(reservoirSampleSize, flowGenerator.FlowResult.Count);

                output.WriteLine("Avaliação de desempenho:");
                output.WriteLine("Erro percentual agregado = soma dos erros absolutos / total de itens reais.");
                output.WriteLine("Tempo e vazão medem somente o processamento dos itens; geração e publicação estão fora da medição.");
                output.WriteLine("Erro do Reservoir Sampling calculado após escalar a amostra para o tamanho total do fluxo.");

                reservoirEvaluation = performanceEvaluator.Evaluate(
                    "Reservoir Sampling",
                    flowGenerator.FlowResult,
                    flowGenerator.FlowResultHistogram,
                    item => reservoirSampling.Receive(item),
                    reservoirSampling.PublishResults,
                    reservoirScale);
                countMinEvaluation = performanceEvaluator.Evaluate(
                    "Count-Min Sketch",
                    flowGenerator.FlowResult,
                    flowGenerator.FlowResultHistogram,
                    item => countMinSketch.Receive(item),
                    countMinSketch.PublishResults);
                learnedCountMinEvaluation = performanceEvaluator.Evaluate(
                    "Learned Count-Min Sketch",
                    flowGenerator.FlowResult,
                    flowGenerator.FlowResultHistogram,
                    item => learnedCountMinSketch.Receive(item),
                    learnedCountMinSketch.PublishResults);

                WriteEvaluation(output, reservoirEvaluation);
                WriteEvaluation(output, countMinEvaluation);
                WriteEvaluation(output, learnedCountMinEvaluation);
                output.WriteLine("");

                WriteGlobalEvaluation(globalOutput, flowSize, distribution, standardDeviation, cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity,
                    reservoirEvaluation, countMinEvaluation, learnedCountMinEvaluation);
                WriteGlobalCsvEvaluation(globalCsvOutput, flowSize, maxValue, distribution, peaks, standardDeviation, cmsDepth, cmsWidth,
                    reservoirSampleSize, candidateCapacity, reservoirEvaluation, countMinEvaluation, learnedCountMinEvaluation);

                output.WriteLine("Final results:");

                output.WriteLine("Reservoir Sampling Results:");
                output.PrintHistogramBar(reservoirSampling.PublishResults());

                output.WriteLine("Count Min Sketch Results:");
                output.PrintHistogramBar(countMinSketch.PublishResults());

                output.WriteLine("Learned Count Min Sketch Results:");
                output.PrintHistogramBar(learnedCountMinSketch.PublishResults());

                output.WriteLine("Flow Generator Histogram:");
                output.PrintHistogramBar(flowGenerator.FlowResultHistogram);
            }

            Console.WriteLine($"Results written to: {Path.GetFullPath(outputFilePath)}");
            return new PerformanceEvaluationResults(
                reservoirEvaluation,
                countMinEvaluation,
                learnedCountMinEvaluation);
        }

        private static string GetDistributionName(FlowDistribution distribution)
        {
            return distribution switch
            {
                FlowDistribution.Random => "Random",
                FlowDistribution.BellCurve => "RandomPeaksBellCurve",
                _ => throw new ArgumentOutOfRangeException(nameof(distribution), distribution, "Distribuição não suportada.")
            };
        }

        private static void WriteEvaluation(TextFileOutput output, PerformanceEvaluationResult result)
        {
            output.WriteLine($"{result.AlgorithmName}:");
            output.WriteLine($"  Tempo para processar o fluxo: {result.ElapsedMilliseconds:F2} ms");
            output.WriteLine($"  Vazão: {result.ThroughputItemsPerSecond:F0} itens/s");
            output.WriteLine($"  Erro percentual: {result.ErrorPercentage:F2}%");
        }

        private static void WriteGlobalEvaluation(
            TextFileOutput output,
            int flowSize,
            FlowDistribution distribution,
            double standardDeviation,
            int cmsDepth,
            int cmsWidth,
            int reservoirSampleSize,
            int candidateCapacity,
            params PerformanceEvaluationResult[] results)
        {
            output.WriteLine($"Execução: distribuição={GetDistributionName(distribution)}, fluxo={flowSize}, desvio={standardDeviation:F2}, CMS={cmsDepth}x{cmsWidth}, amostra={reservoirSampleSize}, candidatos={candidateCapacity}");
            foreach (PerformanceEvaluationResult result in results)
            {
                output.WriteLine($"  {result.AlgorithmName}: tempo={result.ElapsedMilliseconds:F2} ms, vazão={result.ThroughputItemsPerSecond:F0} itens/s, erro={result.ErrorPercentage:F2}%");
            }
            output.WriteLine("");
        }

        private static void WriteGlobalCsvHeader(StreamWriter output)
        {
            output.WriteLine("Distribution,FlowSize,MaxValue,Peaks,StandardDeviation,CmsDepth,CmsWidth,ReservoirSampleSize,CandidateCapacity,ReservoirSamplingElapsedMs,ReservoirSamplingThroughputItemsPerSecond,ReservoirSamplingErrorPercentage,CountMinSketchElapsedMs,CountMinSketchThroughputItemsPerSecond,CountMinSketchErrorPercentage,LearnedCountMinSketchElapsedMs,LearnedCountMinSketchThroughputItemsPerSecond,LearnedCountMinSketchErrorPercentage");
        }

        private static void WriteGlobalCsvEvaluation(
            StreamWriter output,
            int flowSize,
            int maxValue,
            FlowDistribution distribution,
            int peaks,
            double standardDeviation,
            int cmsDepth,
            int cmsWidth,
            int reservoirSampleSize,
            int candidateCapacity,
            PerformanceEvaluationResult reservoirSampling,
            PerformanceEvaluationResult countMinSketch,
            PerformanceEvaluationResult learnedCountMinSketch)
        {
            string[] fields =
            [
                GetDistributionName(distribution),
                flowSize.ToString(CultureInfo.InvariantCulture),
                maxValue.ToString(CultureInfo.InvariantCulture),
                peaks.ToString(CultureInfo.InvariantCulture),
                standardDeviation.ToString(CultureInfo.InvariantCulture),
                cmsDepth.ToString(CultureInfo.InvariantCulture),
                cmsWidth.ToString(CultureInfo.InvariantCulture),
                reservoirSampleSize.ToString(CultureInfo.InvariantCulture),
                candidateCapacity.ToString(CultureInfo.InvariantCulture),
                reservoirSampling.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture),
                reservoirSampling.ThroughputItemsPerSecond.ToString(CultureInfo.InvariantCulture),
                reservoirSampling.ErrorPercentage.ToString(CultureInfo.InvariantCulture),
                countMinSketch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture),
                countMinSketch.ThroughputItemsPerSecond.ToString(CultureInfo.InvariantCulture),
                countMinSketch.ErrorPercentage.ToString(CultureInfo.InvariantCulture),
                learnedCountMinSketch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture),
                learnedCountMinSketch.ThroughputItemsPerSecond.ToString(CultureInfo.InvariantCulture),
                learnedCountMinSketch.ErrorPercentage.ToString(CultureInfo.InvariantCulture)
            ];

            output.WriteLine(string.Join(",", fields.Select(EscapeCsvField)));
        }

        private static string EscapeCsvField(string field)
        {
            if (field.IndexOfAny([',', '"', '\r', '\n']) < 0)
            {
                return field;
            }

            return $"\"{field.Replace("\"", "\"\"")}\"";
        }

        private static bool UsesStandardDeviation(FlowDistribution distribution)
        {
            return distribution is FlowDistribution.BellCurve;
        }
    }
}
