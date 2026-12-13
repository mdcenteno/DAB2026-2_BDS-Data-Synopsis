namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed class PerformanceEvaluationResults
    {
        public PerformanceEvaluationResult ReservoirSampling { get; }
        public PerformanceEvaluationResult CountMinSketch { get; }
        public PerformanceEvaluationResult LearnedCountMinSketch { get; }

        public PerformanceEvaluationResults(
            PerformanceEvaluationResult reservoirSampling,
            PerformanceEvaluationResult countMinSketch,
            PerformanceEvaluationResult learnedCountMinSketch)
        {
            ReservoirSampling = reservoirSampling;
            CountMinSketch = countMinSketch;
            LearnedCountMinSketch = learnedCountMinSketch;
        }
    }
}
