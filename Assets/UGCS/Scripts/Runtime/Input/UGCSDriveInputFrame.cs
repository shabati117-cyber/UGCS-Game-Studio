namespace UGCS.Input
{
    /// <summary>Normalized driving input sampled by vehicle controllers.</summary>
    public struct UGCSDriveInputFrame
    {
        public float Steering { get; }
        public float Throttle { get; }
        public float Brake { get; }
        public bool Handbrake { get; }

        public UGCSDriveInputFrame(float steering, float throttle, float brake, bool handbrake)
        {
            Steering = ClampSigned(steering);
            Throttle = Clamp01(throttle);
            Brake = Clamp01(brake);
            Handbrake = handbrake;
        }

        private static float Clamp01(float value) => value < 0f ? 0f : value > 1f ? 1f : value;
        private static float ClampSigned(float value) => value < -1f ? -1f : value > 1f ? 1f : value;
    }
}
