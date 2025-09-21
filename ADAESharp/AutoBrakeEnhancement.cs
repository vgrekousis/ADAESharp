
namespace ADAESharp
{
    public class AutoBrakeEnhancement
    {
        // Constants
        const float ADAE_GROUNDSPEED_LIMIT = 33.0f;
        const float ADAE_MASTER_CAUTION_DURATION = 3.0f;
        const float ADAE_AUTOBRAKE_DEBOUNCE_DURATION = 0.0f;

        bool previousAutobrake = false; // static in C++ → field-level in C#

        public void ADAE(float elapsed)
        {
            if (MyDataRefs.TA321.IsResolved())
            {
                int autoBrkLo = XPLM.XPLMGetDatai(MyDataRefs.TA321.AutoBrkLo!.Value);
                int autoBrkMed = XPLM.XPLMGetDatai(MyDataRefs.TA321.AutoBrkMed!.Value);
                int autoBrkMax = XPLM.XPLMGetDatai(MyDataRefs.TA321.AutoBrkMax!.Value);

                if (autoBrkLo == 2 || autoBrkMed == 2 || autoBrkMax == 2 ||
                    autoBrkLo == 1 || autoBrkMed == 1 || autoBrkMax == 1)
                {
                    MyAircraft.autobrake = true;
                    MyAircraft.autobrakeDebounceTimer = ADAE_AUTOBRAKE_DEBOUNCE_DURATION;
                }
                else
                {
                    if (MyAircraft.autobrake)
                    {
                        MyAircraft.autobrakeDebounceTimer -= elapsed;
                        if (MyAircraft.autobrakeDebounceTimer <= 0.0f)
                        {
                            MyAircraft.autobrake = false;
                        }
                    }
                }

                if (MyAircraft.masterCautionTimer > 0.0f)
                {
                    float lMasterCautAnim = XPLM.XPLMGetDataf(MyDataRefs.TA321.LMasterCautAnim!.Value);
                    float rMasterCautAnim = XPLM.XPLMGetDataf(MyDataRefs.TA321.RMasterCautAnim!.Value);

                    bool masterCautionPressed = (lMasterCautAnim > 0.0f) || (rMasterCautAnim > 0.0f);

                    if (!masterCautionPressed && !MyAircraft.autobrake)
                    {
                        MyAircraft.masterCautionTimer -= elapsed;
                        if (MyAircraft.masterCautionTimer <= 0.0f)
                        {
                            XPLM.XPLMSetDatai(MyDataRefs.TA321.MasterCaut!.Value, MyAircraft.masterCaution);
                        }
                        else
                        {
                            XPLM.XPLMSetDatai(MyDataRefs.TA321.MasterCaut!.Value, 1);
                        }
                    }
                    else
                    {
                        MyAircraft.masterCautionTimer = 0.0f;
                        if (masterCautionPressed)
                        {
                            XPLM.XPLMSetDatai(MyDataRefs.TA321.MasterCaut!.Value, 0);
                        }
                        else
                        {
                            XPLM.XPLMSetDatai(MyDataRefs.TA321.MasterCaut!.Value, MyAircraft.masterCaution);
                        }
                    }
                }

                if (previousAutobrake)
                {
                    if (!MyAircraft.autobrake)
                    {
                        previousAutobrake = false;

                        int ecamFlightPhase = XPLM.XPLMGetDatai(MyDataRefs.TA321.ECAMFlightPhase!.Value);
                        float gsCapt = XPLM.XPLMGetDataf(MyDataRefs.TA321.GSCapt!.Value);
                        float gsFO = XPLM.XPLMGetDataf(MyDataRefs.TA321.GSFO!.Value);

                        if ((ecamFlightPhase < 5 || ecamFlightPhase > 7) &&
                            (gsCapt >= ADAE_GROUNDSPEED_LIMIT || gsFO >= ADAE_GROUNDSPEED_LIMIT))
                        {
                            if (MyAircraft.ADAE)
                            {
                                if (MyAircraft.masterCautionTimer <= 0.0f)
                                {
                                    MyAircraft.masterCaution = XPLM.XPLMGetDatai(MyDataRefs.TA321.MasterCaut!.Value);
                                    XPLM.XPLMSetDatai(MyDataRefs.TA321.MasterCaut.Value, 1);
                                }

                                MyAircraft.masterCautionTimer = ADAE_MASTER_CAUTION_DURATION;
                                //sound[0].Start(); // Autobrake off call0out? // This will be handled differently. Keep disabled.
                            }
                        }
                    }
                }
                else
                {
                    if (MyAircraft.autobrake)
                    {
                        previousAutobrake = true;
                    }
                }
            }
        }
    }
}
