using System;
using System.Collections.Generic;
using System.Text;

namespace DAB2026_2_BDS_Data_Synopsis
{
    internal class Inspector
    {
        const int snapshotCount = 4;
        int nextSnapshot = 1;

        int flowSize;
        FlowGenerator flowGenerator;

        public Inspector(int flowSize, FlowGenerator flowGenerator)
        {
            this.flowSize = flowSize;
            this.flowGenerator = flowGenerator;
        }
        public int Snapshot(int i, TextFileOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);

            int processedItems = i + 1;
            int snapshotIteration = (flowSize * nextSnapshot + snapshotCount - 1) / snapshotCount;
            if (processedItems >= snapshotIteration)
            {
                output.WriteLine($"Processed Items: {processedItems}");
                output.WriteLine($"Flow Generator Snapshot {nextSnapshot}/{snapshotCount} ({processedItems * 100 / flowSize}%):");
                output.PrintHistogramBar(flowGenerator.FlowResultHistogram);
                nextSnapshot++;
            }

            return nextSnapshot;
        }


    }
}
