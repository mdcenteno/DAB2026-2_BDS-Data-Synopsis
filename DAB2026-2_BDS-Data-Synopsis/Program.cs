namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int flowSize = 1000000;
            int maxValue = 200;

            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
            ReservoirSampling reservoirSampling = new ReservoirSampling(100);
            CountMinSketch countMinSketch = new CountMinSketch(depth: 5, width: 64);
            Inspector inspector = new Inspector(flowSize, flowGenerator);

            for (int i = 0; i < flowSize; i++)
            {
                int item;
                //item = flowGenerator.spitOutRandom();
                //item = flowGenerator.spitOutBellCurve(3.0);
                //item = flowGenerator.spitOutBellCurveWithMovingPeak(1.0, flowSize);
                item = flowGenerator.spitOutBellCurveWithTwoPeaks(1.0, flowSize);
                //item = flowGenerator.spitOutBellCurveWithRandomPeaks(1.0, flowSize, 3);
                reservoirSampling.Receive(item);
                countMinSketch.Receive(item);

                inspector.Snapshot(i);
            }

            Console.WriteLine("Final results:");

            Console.WriteLine("Reservoir Sampling Results:");
            Printer.PrintHistogramBar(reservoirSampling.PublishResults());

            Console.WriteLine("Count Min Sketch Results:");
            Printer.PrintHistogramBar(countMinSketch.PublishResults());

            Console.WriteLine("Flow Generator Histogram:");
            Printer.PrintHistogramBar(flowGenerator.FlowResultHistogram);

            //Console.WriteLine("Flow Generator Result:");
            //Printer.PrintList(flowGenerator.FlowResult);
        }

        private static int SnapShop(int flowSize, FlowGenerator flowGenerator, int snapshotCount, int nextSnapshot, int i)
        {
            int processedItems = i + 1;
            int snapshotIteration = (flowSize * nextSnapshot + snapshotCount - 1) / snapshotCount;
            if (processedItems >= snapshotIteration)
            {
                Console.WriteLine($"Processed Items: {processedItems}");
                Console.WriteLine($"Flow Generator Snapshot {nextSnapshot}/{snapshotCount} ({processedItems * 100 / flowSize}%):");
                Printer.PrintHistogramBar(flowGenerator.FlowResultHistogram);
                nextSnapshot++;
            }

            return nextSnapshot;
        }
    }
}
