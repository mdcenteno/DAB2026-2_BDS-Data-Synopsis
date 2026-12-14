namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed record PerformanceEvaluationOutputData(
        int FlowSize,
        int MaxValue,
        string DistributionName,
        bool HasRandomPeaks,
        int Peaks,
        double StandardDeviation,
        int CmsDepth,
        int CmsWidth,
        int ReservoirSampleSize,
        int CandidateCapacity,
        PerformanceEvaluationResult ReservoirSamplingEvaluation,
        PerformanceEvaluationResult CountMinSketchEvaluation,
        PerformanceEvaluationResult LearnedCountMinSketchEvaluation,
        SortedDictionary<int, int> ReservoirSamplingHistogram,
        SortedDictionary<int, int> CountMinSketchHistogram,
        SortedDictionary<int, int> LearnedCountMinSketchHistogram,
        SortedDictionary<int, int> FlowGeneratorHistogram);
}
