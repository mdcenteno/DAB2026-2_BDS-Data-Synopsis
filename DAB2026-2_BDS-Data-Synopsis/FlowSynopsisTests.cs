namespace DAB2026_2_BDS_Data_Synopsis
{
    internal static class FlowSynopsisTests
    {
        public static void TesteArvore(int flowSize, int maxValue, FlowDistribution? selectedDistribution = null)
        {
            int peaks = 4;
            double startStandardDeviation = 48.0;
            int minimumStandardDeviationMultiplier = 1;
            int maximumStandardDeviationMultiplier = 2;
            int startCmsDepth = 8;
            int startCmsWidth = 64;
            int minimumCmsWidthMultiplier = 1;
            int maximumCmsWidthMultiplier = 4;
            int cmsWidthMultiplierStep = 4;
            int startCandidateCapacity = 256;
            int minimumCandidateCapacityMultiplier = 1;
            int maximumCandidateCapacityMultiplier = 16;
            int candidateCapacityMultiplierStep = 2;

            double standardDeviation;
            int cmsDepth;
            int cmsWidth;
            int reservoirSampleSize;
            int candidateCapacity;

            var distributions = Enum.GetValues<FlowDistribution>();
            if (selectedDistribution.HasValue)
            {
                distributions = [selectedDistribution.Value];
            }

            string executionTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string globalOutputFilePath = Path.Combine("output", $"results_{executionTimestamp}.txt");

            using TextFileOutput globalOutput = new TextFileOutput(globalOutputFilePath, append: false, addTimestamp: false);
            globalOutput.WriteLine("Resumo global da execução");
            globalOutput.WriteLine($"Início: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            globalOutput.WriteLine("");

            foreach (var distribution in distributions)
            {
                int firstStandardDeviationMultiplier = minimumStandardDeviationMultiplier;
                int lastStandardDeviationMultiplier = UsesStandardDeviation(distribution)
                    ? maximumStandardDeviationMultiplier
                    : minimumStandardDeviationMultiplier;

                PerformanceEvaluationResults results;

                for (int standardDeviationMultiplier = minimumStandardDeviationMultiplier;
                     standardDeviationMultiplier <= maximumStandardDeviationMultiplier;
                     standardDeviationMultiplier++)
                {
                    standardDeviation = startStandardDeviation * standardDeviationMultiplier;
                    for (int cmsWidthMultiplier = minimumCmsWidthMultiplier;
                         cmsWidthMultiplier <= maximumCmsWidthMultiplier;
                         cmsWidthMultiplier *= cmsWidthMultiplierStep)
                    {
                        cmsDepth = startCmsDepth;
                        cmsWidth = startCmsWidth * cmsWidthMultiplier * 2;
                        reservoirSampleSize = cmsWidth * cmsDepth;

                        for (int candidateCapacityMultiplier = minimumCandidateCapacityMultiplier;
                             candidateCapacityMultiplier <= maximumCandidateCapacityMultiplier;
                             candidateCapacityMultiplier *= candidateCapacityMultiplierStep)
                        {
                            candidateCapacity = startCandidateCapacity * candidateCapacityMultiplier;
                            Console.WriteLine("LCMS Candidate Capacity: " + candidateCapacity);

                            ReservoirSampling reservoirSampling = new ReservoirSampling(reservoirSampleSize);
                            CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
                            LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);
                            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
                            PerformanceEvaluator performanceEvaluator = new PerformanceEvaluator();

                            results = TestaFluxo(flowSize, maxValue, flowGenerator, performanceEvaluator, standardDeviation, cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity, peaks, distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutput);

                            if (results.LearnedCountMinSketch.ErrorPercentage == 0)
                            {
                                break;
                            }
                        }
                    }
                }
            }

            globalOutput.WriteLine($"Fim: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Global results written to: {Path.GetFullPath(globalOutputFilePath)}");
        }

        public static void TesteInstancia(int flowSize, int maxValue)
        {
            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
            PerformanceEvaluator performanceEvaluator = new PerformanceEvaluator();
            FlowDistribution distribution = FlowDistribution.TwoPeaksBellCurve;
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
            using TextFileOutput globalOutput = new TextFileOutput(globalOutputFilePath, append: false, addTimestamp: false);
            globalOutput.WriteLine("Resumo global da execução");
            globalOutput.WriteLine($"Início: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            globalOutput.WriteLine("");

            _ = TestaFluxo(flowSize, maxValue, flowGenerator, performanceEvaluator, standardDeviation, cmsDepth, cmsWidth, reservoirSampleSize, candidateCapacity, 4, distribution, reservoirSampling, countMinSketch, learnedCountMinSketch, globalOutput);
            globalOutput.WriteLine($"Fim: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Global results written to: {Path.GetFullPath(globalOutputFilePath)}");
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
            int picos,
            FlowDistribution distribution,
            ReservoirSampling reservoirSampling, CountMinSketch countMinSketch, LearnedCountMinSketch learnedCountMinSketch,
            TextFileOutput globalOutput)
        {
            Console.WriteLine($"Flow Distribution: {distribution}");
            Console.WriteLine("Standard Deviation: " + standardDeviation);
            Console.WriteLine("CMS Depth: " + cmsDepth);
            Console.WriteLine("CMS Width: " + cmsWidth);
            Console.WriteLine("Reservoir Sample Size: " + reservoirSampleSize);

            string outputFilePath = Path.Combine("output", $"histogram_{GetDistributionName(distribution)}_SD_{(int)standardDeviation}_D_{cmsDepth}_W_{cmsWidth}_C_{candidateCapacity}_{DateTime.Now:yyyyMMdd_HHmmss}");
            PerformanceEvaluationResult reservoirEvaluation;
            PerformanceEvaluationResult countMinEvaluation;
            PerformanceEvaluationResult learnedCountMinEvaluation;

            using (TextFileOutput output = new TextFileOutput(outputFilePath))
            {
                output.WriteLine("Parâmetros da execução:");
                output.WriteLine($"Tamanho do fluxo: {flowSize} itens");
                if (distribution == FlowDistribution.RandomPeaksBellCurve)
                {
                    output.WriteLine($"Picos aleatórios no fluxo: {picos}");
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
                        FlowDistribution.Random => flowGenerator.spitOutRandom(),
                        FlowDistribution.Zipf => flowGenerator.spitOutZipf(1.0),
                        FlowDistribution.BellCurve => flowGenerator.spitOutBellCurve(standardDeviation),
                        FlowDistribution.MovingPeakBellCurve => flowGenerator.spitOutBellCurveWithMovingPeak(standardDeviation, flowSize),
                        FlowDistribution.TwoPeaksBellCurve => flowGenerator.spitOutBellCurveWithTwoPeaks(standardDeviation, flowSize),
                        FlowDistribution.RandomPeaksBellCurve => flowGenerator.spitOutBellCurveWithRandomPeaks(standardDeviation, flowSize, picos),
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
                FlowDistribution.Zipf => "Zipf",
                FlowDistribution.BellCurve => "BellCurve",
                FlowDistribution.MovingPeakBellCurve => "MovingPeakBellCurve",
                FlowDistribution.TwoPeaksBellCurve => "TwoPeaksBellCurve",
                FlowDistribution.RandomPeaksBellCurve => "RandomPeaksBellCurve",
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

        private static bool UsesStandardDeviation(FlowDistribution distribution)
        {
            return distribution is FlowDistribution.BellCurve
                or FlowDistribution.MovingPeakBellCurve
                or FlowDistribution.TwoPeaksBellCurve
                or FlowDistribution.RandomPeaksBellCurve;
        }
    }
}
