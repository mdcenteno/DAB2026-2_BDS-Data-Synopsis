using System.Diagnostics;

namespace DAB2026_2_BDS_Data_Synopsis
{
    public sealed record PerformanceEvaluationResult(
        string AlgorithmName,
        double ElapsedMilliseconds,
        double ThroughputItemsPerSecond,
        double ErrorPercentage);

    public sealed class PerformanceEvaluator
    {
        public PerformanceEvaluationResult Evaluate(
            string algorithmName,
            IReadOnlyList<int> flow,
            SortedDictionary<int, int> actualFrequencies,
            Action<int> receive,
            Func<SortedDictionary<int, int>> publishResults,
            double estimateScale = 1.0)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(algorithmName);
            ArgumentNullException.ThrowIfNull(flow);
            ArgumentNullException.ThrowIfNull(actualFrequencies);
            ArgumentNullException.ThrowIfNull(receive);
            ArgumentNullException.ThrowIfNull(publishResults);

            if (flow.Count == 0)
            {
                throw new ArgumentException("O fluxo deve conter pelo menos um item.", nameof(flow));
            }

            if (!double.IsFinite(estimateScale) || estimateScale <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(estimateScale), "O fator de escala deve ser finito e maior que zero.");
            }

            Stopwatch stopwatch = Stopwatch.StartNew();
            foreach (int item in flow)
            {
                receive(item);
            }
            stopwatch.Stop();

            SortedDictionary<int, int> estimatedFrequencies = publishResults();
            double absoluteError = 0;

            foreach (KeyValuePair<int, int> actual in actualFrequencies)
            {
                int estimatedCount = estimatedFrequencies.TryGetValue(actual.Key, out int count)
                    ? count
                    : 0;
                absoluteError += Math.Abs(estimatedCount * estimateScale - actual.Value);
            }

            foreach (KeyValuePair<int, int> estimated in estimatedFrequencies)
            {
                if (!actualFrequencies.ContainsKey(estimated.Key))
                {
                    absoluteError += estimated.Value * estimateScale;
                }
            }

            double errorPercentage = absoluteError / flow.Count * 100.0;
            double throughput = flow.Count / stopwatch.Elapsed.TotalSeconds;

            return new PerformanceEvaluationResult(
                algorithmName,
                stopwatch.Elapsed.TotalMilliseconds,
                throughput,
                errorPercentage);
        }
    }
}
