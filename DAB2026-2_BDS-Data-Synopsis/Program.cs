namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int flowSize = 10000000;
            int maxValue = 400000;
            double standardDeviation = 24.0;
            int reservoirSampleSize = 100;
            int cmsDepth = 32;
            int cmsWidth = 128;
            int candidateCapacity = 256;
            FlowDistribution distribution = FlowDistribution.BellCurveWithRandomPeaks;

            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
            ReservoirSampling reservoirSampling = new ReservoirSampling(reservoirSampleSize);
            CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
            LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);
            Inspector inspector = new Inspector(flowSize, flowGenerator);
            PerformanceEvaluator performanceEvaluator = new PerformanceEvaluator();
            string outputFilePath = Path.Combine("output", "results");

            using (TextFileOutput output = new TextFileOutput(outputFilePath))
            {
                output.WriteLine("Parâmetros da execução:");
                output.WriteLine($"Tamanho do fluxo: {flowSize} itens");
                output.WriteLine($"Domínio dos valores: 0 a {maxValue - 1} (maxValue = {maxValue})");
                output.WriteLine($"Distribuição: {GetDistributionName(distribution)}");
                output.WriteLine($"Desvio padrão: {standardDeviation}");
                output.WriteLine($"Tamanho da amostra Reservoir Sampling: {reservoirSampleSize}");
                output.WriteLine($"Count-Min Sketch: profundidade = {cmsDepth}, largura = {cmsWidth}");
                output.WriteLine($"Capacidade de candidatos do Learned Count-Min Sketch: {candidateCapacity}");
                output.WriteLine("");

                for (int i = 0; i < flowSize; i++)
                {
                    int item = distribution switch
                    {
                        FlowDistribution.Random => flowGenerator.spitOutRandom(),
                        FlowDistribution.Zipf => flowGenerator.spitOutZipf(1.0),
                        FlowDistribution.BellCurve => flowGenerator.spitOutBellCurve(standardDeviation),
                        FlowDistribution.BellCurveWithMovingPeak => flowGenerator.spitOutBellCurveWithMovingPeak(standardDeviation, flowSize),
                        FlowDistribution.BellCurveWithTwoPeaks => flowGenerator.spitOutBellCurveWithTwoPeaks(standardDeviation, flowSize),
                        FlowDistribution.BellCurveWithRandomPeaks => flowGenerator.spitOutBellCurveWithRandomPeaks(standardDeviation, flowSize, 5),
                        _ => throw new ArgumentOutOfRangeException(nameof(distribution), distribution, "Distribuição não suportada.")
                    };

                    //inspector.Snapshot(i, output);
                }

                double reservoirScale = flowGenerator.FlowResult.Count
                    / (double)Math.Min(reservoirSampleSize, flowGenerator.FlowResult.Count);
                PerformanceEvaluationResult reservoirEvaluation = performanceEvaluator.Evaluate(
                    "Reservoir Sampling",
                    flowGenerator.FlowResult,
                    flowGenerator.FlowResultHistogram,
                    item => reservoirSampling.Receive(item),
                    reservoirSampling.PublishResults,
                    reservoirScale);
                PerformanceEvaluationResult countMinEvaluation = performanceEvaluator.Evaluate(
                    "Count-Min Sketch",
                    flowGenerator.FlowResult,
                    flowGenerator.FlowResultHistogram,
                    item => countMinSketch.Receive(item),
                    countMinSketch.PublishResults);
                PerformanceEvaluationResult learnedCountMinEvaluation = performanceEvaluator.Evaluate(
                    "Learned Count-Min Sketch",
                    flowGenerator.FlowResult,
                    flowGenerator.FlowResultHistogram,
                    item => learnedCountMinSketch.Receive(item),
                    learnedCountMinSketch.PublishResults);

                output.WriteLine("Avaliação de desempenho:");
                output.WriteLine("Erro percentual agregado = soma dos erros absolutos / total de itens reais.");
                output.WriteLine("Tempo e vazão medem somente o processamento dos itens; geração e publicação estão fora da medição.");
                output.WriteLine("Erro do Reservoir Sampling calculado após escalar a amostra para o tamanho total do fluxo.");
                WriteEvaluation(output, reservoirEvaluation);
                WriteEvaluation(output, countMinEvaluation);
                WriteEvaluation(output, learnedCountMinEvaluation);
                output.WriteLine("");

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
        }

        private static string GetDistributionName(FlowDistribution distribution)
        {
            return distribution switch
            {
                FlowDistribution.Random => "Aleatória uniforme",
                FlowDistribution.Zipf => "Zipf",
                FlowDistribution.BellCurve => "Curva de sino",
                FlowDistribution.BellCurveWithMovingPeak => "Curva de sino com pico móvel",
                FlowDistribution.BellCurveWithTwoPeaks => "Curva de sino com dois picos",
                FlowDistribution.BellCurveWithRandomPeaks => "Curva de sino com picos aleatórios",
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
    }
}
