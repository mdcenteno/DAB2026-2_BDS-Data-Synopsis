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
                CmsDepths = [4],
                CmsWidths = [128, 256],
                CandidateCapacities = [256],
                Peaks = [1],
                StandardDeviations = [30.0, 60.0]
            };

            FlowSynopsisTests.TesteArvore(parameters);
        }
    }
}
