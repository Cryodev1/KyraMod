using Reactor.Utilities;

namespace KyraMod.Patches;

public static class MainMenuPatch
{
    public static void Register()
    {
        ReactorCredits.Register<KyraModPlugin>(ReactorCredits.AlwaysShow);
    }
}
