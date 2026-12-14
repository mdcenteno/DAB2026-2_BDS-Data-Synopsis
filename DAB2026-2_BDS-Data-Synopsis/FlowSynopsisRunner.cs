namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class FlowSynopsisRunner
    {
        public void Run()
        {
            FlowSynopsisParameters parameters = new()
            {
                FlowSize = 100000,
                MaxValue = 10000,
                CmsDepths = [8],
                CmsWidths = [1024, 2048],
                CandidateCapacities = [1024, 2048],
                Peaks = [1, 2, 4],
                StandardDeviations = [60.0, 120.0, 180.0, 240.0]
            };

            //FlowSynopsisTests.TesteInstancia(parameters.FlowSize, parameters.MaxValue, FlowDistribution.BellCurve);
            FlowSynopsisTests.TesteArvore(parameters);
        }
    }
}
