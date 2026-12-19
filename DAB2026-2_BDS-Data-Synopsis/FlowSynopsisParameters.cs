using System.Globalization;

namespace DAB2026_2_BDS_Data_Synopsis
{
    internal sealed class FlowSynopsisParameters
    {
        // Flow parameters
        public required int FlowSize { get; init; }
        public required int MaxValue { get; init; }
        // Memory budget parameters
        public required int[] CmsDepths { get; init; }
        public required int[] CmsWidths { get; init; }
        public required int[] CandidateCapacities { get; init; }
        // Bell Curve parameters
        public required int[] Peaks { get; init; }
        public required double[] StandardDeviations { get; init; }
        public required int AdjustLcms { get; init; }

        public override string ToString()
        {
            string standardDeviations = string.Join(", ", StandardDeviations.Select(value => value.ToString(CultureInfo.InvariantCulture)));
            return $"fs={FlowSize},mv={MaxValue},cmsDepths=[{string.Join(", ", CmsDepths)}],cmsWidths=[{string.Join(", ", CmsWidths)}],aLcms={AdjustLcms},lcmsCc=[{string.Join(", ", CandidateCapacities)}],peaks=[{string.Join(", ", Peaks)}],sd=[{standardDeviations}]";
        }
    }
}
