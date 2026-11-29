namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int flowSize = 10000000;
            int maxValue = 100000;
            double standardDeviation = 12.0;
            int reservoirSampleSize = 100;
            int cmsDepth = 8;
            int cmsWidth = 32;
            int candidateCapacity = 64;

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
                output.WriteLine("Distribuição: curva de sino com dois picos");
                output.WriteLine($"Desvio padrão: {standardDeviation}");
                output.WriteLine($"Tamanho da amostra Reservoir Sampling: {reservoirSampleSize}");
                output.WriteLine($"Count-Min Sketch: profundidade = {cmsDepth}, largura = {cmsWidth}");
                output.WriteLine($"Capacidade de candidatos do Learned Count-Min Sketch: {candidateCapacity}");
                output.WriteLine("");

                for (int i = 0; i < flowSize; i++)
                {
                    int item;
                    //item = flowGenerator.spitOutRandom();
                    //item = flowGenerator.spitOutBellCurve(standardDeviation);
                    //item = flowGenerator.spitOutBellCurveWithMovingPeak(standardDeviation, flowSize);
                    item = flowGenerator.spitOutBellCurveWithTwoPeaks(standardDeviation, flowSize);
                    //item = flowGenerator.spitOutBellCurveWithRandomPeaks(standardDeviation, flowSize, 3);
                    //item = flowGenerator.spitOutZipf(1.0);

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

        private static void WriteEvaluation(TextFileOutput output, PerformanceEvaluationResult result)
        {
            output.WriteLine($"{result.AlgorithmName}:");
            output.WriteLine($"  Tempo para processar o fluxo: {result.ElapsedMilliseconds:F2} ms");
            output.WriteLine($"  Vazão: {result.ThroughputItemsPerSecond:F0} itens/s");
            output.WriteLine($"  Erro percentual: {result.ErrorPercentage:F2}%");
        }
    }
}
