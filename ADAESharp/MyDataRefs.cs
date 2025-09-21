namespace ADAESharp
{
    public class MyDataRefs
    {
        public class TA321
        {
            public static nint? AcfLiveryPath => XPLM.XPLMFindDataRef("sim/aircraft/view/acf_livery_path");
            public static nint? AutoBrkLo => XPLM.XPLMFindDataRef("AirbusFBW/AutoBrkLo");
            public static nint? AutoBrkMed => XPLM.XPLMFindDataRef("AirbusFBW/AutoBrkMed");
            public static nint? AutoBrkMax => XPLM.XPLMFindDataRef("AirbusFBW/AutoBrkMax");

            public static nint? GSCapt => XPLM.XPLMFindDataRef("AirbusFBW/GSCapt");
            public static nint? GSFO => XPLM.XPLMFindDataRef("AirbusFBW/GSFO");

            public static nint? MasterCaut => XPLM.XPLMFindDataRef("AirbusFBW/MasterCaut");
            public static nint? RMasterCautAnim => XPLM.XPLMFindDataRef("AirbusFBW/RMasterCautAnim");
            public static nint? LMasterCautAnim => XPLM.XPLMFindDataRef("AirbusFBW/LMasterCautAnim");

            public static nint? ECAMFlightPhase => XPLM.XPLMFindDataRef("AirbusFBW/ECAMFlightPhase");

            public static bool IsResolved()
            {
                // Check all AirbusFBW datarefs exist
                return XPLM.Helpers.AllValid(
                    AutoBrkLo,
                    AutoBrkMed,
                    AutoBrkMax,
                    GSCapt,
                    GSFO,
                    MasterCaut,
                    RMasterCautAnim,
                    LMasterCautAnim,
                    ECAMFlightPhase
                );
            }

        }
    }
}
