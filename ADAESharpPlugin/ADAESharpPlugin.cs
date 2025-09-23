using System;
using ADAESharp;
using XPNet;

[XPlanePlugin(
    "AutoBrakeEnhancement",
    "vas.autobrakeenhancement",
    "Runs ADAE every frame")]

public class ADAESharpPlugin : IXPlanePlugin
{
    private readonly AutoBrakeEnhancement? _abe;
    private IXPFlightLoopHook? _loopHook;
    private IXPlaneApi? _api;

    public ADAESharpPlugin(IXPlaneApi api)
    {
        try
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            _abe = new AutoBrakeEnhancement();

            // Register a flight loop hook to run every frame
            _loopHook = _api.Processing.RegisterFlightLoopHook(TimeSpan.Zero,
                (elapsedSinceLastCall, elapsedTimeSinceLastFlightLoop, counter)
                =>
                {
                    _abe.ADAE((float)elapsedSinceLastCall.TotalSeconds);
                    return TimeSpan.Zero;
                }
            );
        }
        catch (Exception ex) { 
            Console.WriteLine(ex.ToString());
        }

    }

    /// <summary>
    /// Called when the plugin is enabled in X-Plane.
    /// Resolve DataRefs here so ADAE has valid inputs before first tick.
    /// </summary>
    public void Enable()
    {
        // Example Toliss DataRef resolution:
        // var autoBrkLo = _api.DataRefs.Find("AirbusFBW/AutoBrkLo");
        // var autoBrkMed = _api.DataRefs.Find("AirbusFBW/AutoBrkMed");
        // _abe.SetDataRefs(autoBrkLo, autoBrkMed);
    }

    /// <summary>
    /// Called when the plugin is disabled in X-Plane.
    /// </summary>
    public void Disable()
    {
        // Optional: clean up resources or reset state
    }

    /// <summary>
    /// Called when the plugin is unloaded.
    /// Dispose of the flight loop hook to avoid leaks.
    /// </summary>
    public void Dispose()
    {
        _loopHook?.Dispose();
    }
}
