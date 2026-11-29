namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int flowSize = 10000000;
            int maxValue = 100000;
            double standardDeviation = 12.0;
            int cmsDepth = 8;
            int cmsWidth = 64;
            int candidateCapacity = 64;

            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
            ReservoirSampling reservoirSampling = new ReservoirSampling(100);
            CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
            LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);
            Inspector inspector = new Inspector(flowSize, flowGenerator);

            for (int i = 0; i < flowSize; i++)
            {
                int item;
                //item = flowGenerator.spitOutRandom();
                //item = flowGenerator.spitOutBellCurve(3.0);
                //item = flowGenerator.spitOutBellCurveWithMovingPeak(1.0, flowSize);
                item = flowGenerator.spitOutBellCurveWithTwoPeaks(standardDeviation, flowSize);
                //item = flowGenerator.spitOutBellCurveWithRandomPeaks(1.0, flowSize, 3);
                reservoirSampling.Receive(item);
                countMinSketch.Receive(item);
                learnedCountMinSketch.Receive(item);

                //inspector.Snapshot(i);
            }

            Console.WriteLine("Final results:");

            Console.WriteLine("Reservoir Sampling Results:");
            Printer.PrintHistogramBar(reservoirSampling.PublishResults());

            Console.WriteLine("Count Min Sketch Results:");
            Printer.PrintHistogramBar(countMinSketch.PublishResults());

            Console.WriteLine("Learned Count Min Sketch Results:");
            Printer.PrintHistogramBar(learnedCountMinSketch.PublishResults());

            Console.WriteLine("Flow Generator Histogram:");
            Printer.PrintHistogramBar(flowGenerator.FlowResultHistogram);

            //Console.WriteLine("Flow Generator Result:");
            //Printer.PrintList(flowGenerator.FlowResult);
        }
    }
}
