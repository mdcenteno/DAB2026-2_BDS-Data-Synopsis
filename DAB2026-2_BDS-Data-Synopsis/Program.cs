namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int flowSize = 10000000;
            int maxValue = 100000;
            double standardDeviation = 12.0;
            int cmsDepth = 4;
            int cmsWidth = 16;
            int candidateCapacity = 32;

            FlowGenerator flowGenerator = new FlowGenerator(maxValue);
            ReservoirSampling reservoirSampling = new ReservoirSampling(100);
            CountMinSketch countMinSketch = new CountMinSketch(cmsDepth, cmsWidth);
            LearnedCountMinSketch learnedCountMinSketch = new LearnedCountMinSketch(cmsDepth, cmsWidth, candidateCapacity);
            Inspector inspector = new Inspector(flowSize, flowGenerator);
            string outputFilePath = Path.Combine("output", "results.txt");

            using (TextFileOutput output = new TextFileOutput(outputFilePath))
            {
                for (int i = 0; i < flowSize; i++)
                {
                    int item;
                    //item = flowGenerator.spitOutRandom();
                    //item = flowGenerator.spitOutBellCurve(3.0);
                    //item = flowGenerator.spitOutBellCurveWithMovingPeak(1.0, flowSize);
                    item = flowGenerator.spitOutBellCurveWithTwoPeaks(standardDeviation, flowSize);
                    //item = flowGenerator.spitOutBellCurveWithRandomPeaks(1.0, flowSize, 3);
                    //item = flowGenerator.spitOutZipf(1.0);
                    reservoirSampling.Receive(item);
                    countMinSketch.Receive(item);
                    learnedCountMinSketch.Receive(item);

                    inspector.Snapshot(i, output);
                }

                output.WriteLine("Final results:");

                output.WriteLine("Reservoir Sampling Results:");
                output.PrintHistogramBar(reservoirSampling.PublishResults());

                output.WriteLine("Count Min Sketch Results:");
                output.PrintHistogramBar(countMinSketch.PublishResults());

                output.WriteLine("Learned Count Min Sketch Results:");
                output.PrintHistogramBar(learnedCountMinSketch.PublishResults());

                output.WriteLine("Flow Generator Histogram:");
                output.PrintHistogramBar(flowGenerator.FlowResultHistogram);
            }

            Console.WriteLine($"Results written to: {Path.GetFullPath(outputFilePath)}");
        }
    }
}
