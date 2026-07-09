namespace BimQaQc.Core.Profiles
{
    public sealed class ScoreWeights
    {
        public int ErrorWeight { get; set; } = 10;

        public int WarningWeight { get; set; } = 3;

        public int InfoWeight { get; set; } = 1;
    }
}
