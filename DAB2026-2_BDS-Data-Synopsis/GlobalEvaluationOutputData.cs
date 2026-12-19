namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed record GlobalEvaluationOutputData(
        string DistributionName,
        int FlowSize,
        int MaxValue,
        int Peaks,
        double StandardDeviation,
        int CmsDepth,
        int CmsWidth,
        int ReservoirSampleSize,
        int CandidateCapacity,
        int AdjustLcms,
        PerformanceEvaluationResult ReservoirSampling,
        PerformanceEvaluationResult CountMinSketch,
        PerformanceEvaluationResult LearnedCountMinSketch);
}
