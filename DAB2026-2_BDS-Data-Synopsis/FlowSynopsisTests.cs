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
            string globalOutputFolder = Path.Combine(@$"output\{executionTimestamp}_f{flowSize}_v{maxValue}");
            string globalOutputFilePath = Path.Combine(globalOutputFolder, $"results_f{flowSize}_v{maxValue}_{executionTimestamp}.md");
            string globalCsvOutputFilePath = Path.Combine(globalOutputFolder, $"results_f{flowSize}_v{maxValue}_{executionTimestamp}.csv");

            using TextFileOutput globalOutput = new TextFileOutput(globalOutputFilePath, append: false, addTimestamp: false);
            using StreamWriter globalCsvOutput = new StreamWriter(globalCsvOutputFilePath, append: false);
            WriteGlobalCsvHeader(globalCsvOutput);
            globalOutput.WriteLine("# Resumo global da execução");
            globalOutput.WriteLine("");
            globalOutput.WriteLine($"**Início:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            globalOutput.WriteLine("");

            var distributions = Enum.GetValues<FlowDistribution>();
            foreach (var distribution in distributions)
            {
                Dictionary<PerformanceEvaluationAlgorithm, PerformanceEvaluationResult> results;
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
                        distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutputFolder, globalOutput, globalCsvOutput);

                    if (results[PerformanceEvaluationAlgorithm.CountMinSketch].ErrorPercentage == 0)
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
                                            distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutputFolder, globalOutput, globalCsvOutput);

                                        if (results[PerformanceEvaluationAlgorithm.CountMinSketch].ErrorPercentage == 0)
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

            globalOutput.WriteLine("");
            globalOutput.WriteLine($"**Fim:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Global Markdown results written to: {Path.GetFullPath(globalOutputFilePath)}");
            Console.WriteLine($"Global CSV results written to: {Path.GetFullPath(globalCsvOutputFilePath)}");
        }


        private static Dictionary<PerformanceEvaluationAlgorithm, PerformanceEvaluationResult> TestaFluxo(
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
            string outputFolder,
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

            string outputFilePath = Path.Combine($@"{outputFolder}\histogram", $"histogram_{GetDistributionName(distribution)}_P_{peaks}_SD_{(int)standardDeviation}_W_{cmsWidth}_D_{cmsDepth}_C_{candidateCapacity}_{DateTime.Now:yyyyMMdd_HHmmss}");
            PerformanceEvaluationResult reservoirEvaluation;
            PerformanceEvaluationResult countMinEvaluation;
            PerformanceEvaluationResult learnedCountMinEvaluation;

            for (int l = 0; l < flowSize; l++)
            {
                _ = distribution switch
                {
                    FlowDistribution.Random => flowGenerator.GenerateRandom(),
                    FlowDistribution.BellCurve => flowGenerator.GenerateBellCurveWithRandomPeaks(standardDeviation, flowSize, peaks),
                    _ => throw new ArgumentOutOfRangeException(nameof(distribution), distribution, "Distribuição não suportada.")
                };
            }

            double reservoirScale = flowGenerator.FlowResult.Count
                / (double)Math.Min(reservoirSampleSize, flowGenerator.FlowResult.Count);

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

            WriteGlobalEvaluation(globalOutput, flowSize, maxValue, distribution, peaks, standardDeviation, cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity,
                reservoirEvaluation, countMinEvaluation, learnedCountMinEvaluation);
            WriteGlobalCsvEvaluation(globalCsvOutput, flowSize, maxValue, distribution, peaks, standardDeviation, cmsDepth, cmsWidth,
                reservoirSampleSize, candidateCapacity, reservoirEvaluation, countMinEvaluation, learnedCountMinEvaluation);

            return SaidaArquivoTeste(flowSize, maxValue, flowGenerator, standardDeviation, cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity, peaks, distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, outputFilePath, reservoirEvaluation, countMinEvaluation, learnedCountMinEvaluation);
        }

        private static Dictionary<PerformanceEvaluationAlgorithm, PerformanceEvaluationResult> SaidaArquivoTeste(
            int flowSize, int maxValue, FlowGenerator flowGenerator, double standardDeviation, int cmsDepth, 
            int cmsWidth, int reservoirSampleSize, int candidateCapacity, int peaks, FlowDistribution distribution, 
            ReservoirSampling reservoirSampling, CountMinSketch countMinSketch, LearnedCountMinSketch learnedCountMinSketch, 
            string outputFilePath, PerformanceEvaluationResult reservoirEvaluation, PerformanceEvaluationResult countMinEvaluation, 
            PerformanceEvaluationResult learnedCountMinEvaluation)
        {
            PerformanceEvaluationOutputData outputData = new PerformanceEvaluationOutputData(
                flowSize,
                maxValue,
                GetDistributionName(distribution),
                distribution == FlowDistribution.BellCurve,
                peaks,
                standardDeviation,
                cmsDepth,
                cmsWidth,
                reservoirSampleSize,
                candidateCapacity,
                reservoirEvaluation,
                countMinEvaluation,
                learnedCountMinEvaluation,
                reservoirSampling.PublishResults(),
                countMinSketch.PublishResults(),
                learnedCountMinSketch.PublishResults(),
                flowGenerator.FlowResultHistogram);
            new PerformanceEvaluationOutputGenerator().Generate(outputFilePath, outputData);

            Console.WriteLine($"Results written to: {Path.GetFullPath(outputFilePath)}");
            return new Dictionary<PerformanceEvaluationAlgorithm, PerformanceEvaluationResult>
            {
                [PerformanceEvaluationAlgorithm.ReservoirSampling] = reservoirEvaluation,
                [PerformanceEvaluationAlgorithm.CountMinSketch] = countMinEvaluation,
                [PerformanceEvaluationAlgorithm.LearnedCountMinSketch] = learnedCountMinEvaluation
            };
        }

        private static string GetDistributionName(FlowDistribution distribution)
        {
            return distribution switch
            {
                FlowDistribution.Random => "Random",
                FlowDistribution.BellCurve => "BellCurve",
                _ => throw new ArgumentOutOfRangeException(nameof(distribution), distribution, "Distribuição não suportada.")
            };
        }

        private static void WriteGlobalEvaluation(
            TextFileOutput output,
            int flowSize,
            int maxValue,
            FlowDistribution distribution,
            int peaks,
            double standardDeviation,
            int cmsDepth,
            int cmsWidth,
            int reservoirSampleSize,
            int candidateCapacity,
            params PerformanceEvaluationResult[] results)
        {
            output.WriteLine($"## {GetDistributionName(distribution)} - {peaks} picos");
            output.WriteLine("");
            output.WriteLine("### Parâmetros");
            output.WriteLine("");
            output.WriteLine("| Parâmetro | Valor |");
            output.WriteLine("|---|---:|");
            output.WriteLine($"| Tamanho do fluxo | {flowSize} |");
            output.WriteLine($"| Valor máximo | {maxValue} |");
            output.WriteLine($"| Picos | {peaks} |");
            output.WriteLine($"| Desvio padrão | {standardDeviation:F2} |");
            output.WriteLine($"| Profundidade CMS | {cmsDepth} |");
            output.WriteLine($"| Largura CMS | {cmsWidth} |");
            output.WriteLine($"| Tamanho da amostra | {reservoirSampleSize} |");
            output.WriteLine($"| Capacidade de candidatos | {candidateCapacity} |");
            output.WriteLine("");
            output.WriteLine("### Avaliação");
            output.WriteLine("");
            output.WriteLine("| Algoritmo | Tempo (ms) | Vazão (itens/s) | Erro (%) |");
            output.WriteLine("|---|---:|---:|---:|");
            foreach (PerformanceEvaluationResult result in results)
            {
                output.WriteLine($"| {result.AlgorithmName} | {result.ElapsedMilliseconds:F2} | {result.ThroughputItemsPerSecond:F0} | {result.ErrorPercentage:F2} |");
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
