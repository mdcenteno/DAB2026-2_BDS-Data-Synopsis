namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class FlowSynopsisRunner
    {
        public void Run()
        {
            FlowSynopsisParameters parameters = new()
            {
                FlowSize = 1000000,
                MaxValue = 100000,
                CmsDepths = [8],
                CmsWidths = [512, 1024],
                CandidateCapacities = [256, 512, 1024, 2048, 4096],
                Peaks = [1, 2, 3],// 4],
                StandardDeviations = [200.0]//48.0, 96.0]
            };

            //FlowSynopsisTests.TesteInstancia(parameters.FlowSize, parameters.MaxValue, FlowDistribution.BellCurve);
            FlowSynopsisTests.TesteArvore(parameters);
        }
    }
}
