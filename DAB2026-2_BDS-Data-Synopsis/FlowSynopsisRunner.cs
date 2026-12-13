namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class FlowSynopsisRunner
    {
        public void Run()
        {
            int flowSize = 1000000;
            int maxValue = 400000;

            FlowSynopsisTests.TesteInstancia(flowSize, maxValue, FlowDistribution.RandomPeaksBellCurve);
            //FlowSynopsisTests.TesteArvore(flowSize, maxValue);
        }
    }
}
