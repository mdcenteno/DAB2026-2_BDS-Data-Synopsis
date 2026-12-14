namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class FlowSynopsisRunner
    {
        public void Run()
        {
            for (int i = 1; i <= 4; i++)
            {
                FlowSynopsisParameters parameters = new()
                {
                    FlowSize = 100000,
                    MaxValue = 10000,
                    CmsDepths = [4],
                    CmsWidths = [128 * i],
                    CandidateCapacities = [128 * i],
                    Peaks = [1],
                    StandardDeviations = [10.0, 20.0, 40.0]
                };
                FlowSynopsisTests.TesteArvore(parameters);
            }

            for (int i = 1; i <= 3; i++)
            {
                FlowSynopsisParameters parameters = new()
                {
                    FlowSize = 100000,
                    MaxValue = 10000,
                    CmsDepths = [4],
                    CmsWidths = [1024],
                    CandidateCapacities = [1024],
                    Peaks = [i],
                    StandardDeviations = [10.0, 20.0, 40.0]
                };
                FlowSynopsisTests.TesteArvore(parameters);
            }
        }
    }
}
