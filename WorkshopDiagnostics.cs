using MelonLoader;

namespace LocalWorkshop;

internal static class WorkshopDiagnostics
{
    private static MelonPreferences_Entry<bool> detailed;
    internal static void Initialize()
    {
        detailed = MelonPreferences.CreateCategory("LocalWorkshop").CreateEntry(
            "DetailedCatalogueLogs", false, description: "Report the normal steps in catalogue/furniture loading for debugging.");
    }

    internal static void Detail(string message)
    {
        if (detailed?.Value == true) MelonLogger.Msg(message);
    }
}