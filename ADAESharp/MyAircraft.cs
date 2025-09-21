
namespace ADAESharp
{
    public class MyAircraft
    {
        internal static bool autobrake;
        internal static float masterCautionTimer;
        internal static int masterCaution;
        internal static float autobrakeDebounceTimer;

        public static bool ADAE { get; internal set; } = true;
    }
}
