namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed class PerformanceEvaluationOutputGenerator
    {
        public void Generate(string outputFilePath, PerformanceEvaluationOutputData data)
        {
            ArgumentNullException.ThrowIfNull(data);

            using TextFileOutput output = new TextFileOutput(outputFilePath);
            output.WriteLine("Parâmetros da execução:");
            output.WriteLine($"Tamanho do fluxo: {data.FlowSize} itens");
            if (data.HasRandomPeaks)
            {
                output.WriteLine($"Picos aleatórios no fluxo: {data.Peaks}");
            }
            output.WriteLine($"Domínio dos valores: 0 a {data.MaxValue - 1} (maxValue = {data.MaxValue})");
            output.WriteLine($"Distribuição: {data.DistributionName} - {data.Peaks} picos");
            output.WriteLine($"Desvio padrão: {data.StandardDeviation}");
            output.WriteLine($"Tamanho da amostra Reservoir Sampling: {data.ReservoirSampleSize}");
            output.WriteLine($"Count-Min Sketch: profundidade = {data.CmsDepth}, largura = {data.CmsWidth}");
            output.WriteLine($"Capacidade de candidatos do Learned Count-Min Sketch: {data.CandidateCapacity}");
            output.WriteLine("");

            output.WriteLine("Avaliação de desempenho:");
            output.WriteLine("Erro percentual agregado = soma dos erros absolutos / total de itens reais.");
            output.WriteLine("Tempo e vazão medem somente o processamento dos itens; geração e publicação estão fora da medição.");
            output.WriteLine("Erro do Reservoir Sampling calculado após escalar a amostra para o tamanho total do fluxo.");
            WriteEvaluation(output, data.ReservoirSamplingEvaluation);
            WriteEvaluation(output, data.CountMinSketchEvaluation);
            WriteEvaluation(output, data.LearnedCountMinSketchEvaluation);
            output.WriteLine("");

            output.WriteLine("Final results:");
            output.WriteLine("Reservoir Sampling Results:");
            output.PrintHistogramBar(data.ReservoirSamplingHistogram);
            output.WriteLine("Count Min Sketch Results:");
            output.PrintHistogramBar(data.CountMinSketchHistogram);
            output.WriteLine("Learned Count Min Sketch Results:");
            output.PrintHistogramBar(data.LearnedCountMinSketchHistogram);
            output.WriteLine("Flow Generator Histogram:");
            output.PrintHistogramBar(data.FlowGeneratorHistogram);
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
