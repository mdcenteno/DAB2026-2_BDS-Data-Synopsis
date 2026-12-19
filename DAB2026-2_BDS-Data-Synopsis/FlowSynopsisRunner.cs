namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class FlowSynopsisRunner
    {
        public void Run()
        {
            for (int i = 1; i <= 1; i++)
            {
                FlowSynopsisParameters parameters = new()
                {
                    FlowSize = (int)Math.Pow(2, 20),
                    MaxValue = (int)Math.Pow(2, 14),
                    CmsDepths = [(int)Math.Pow(2, 2)],
                    CmsWidths = [(int)Math.Pow(2, 8)],
                    CandidateCapacities = [(int)Math.Pow(2, 8)],
                    AdjustLcms = 2,
                    Peaks = [i],
                    StandardDeviations = [30]
                };
                FlowSynopsisTests.ArvoreTestes(parameters);
            }
        }
    }
}
