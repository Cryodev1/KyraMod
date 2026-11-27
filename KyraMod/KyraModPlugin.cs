using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Reactor;
using Reactor.Utilities;
using KyraMod.Patches;
using MiraAPI.PluginLoading;
using Reactor.Networking.Attributes;
using Reactor.Networking;
using Reactor.Patches;
using TMPro;
using CorsacCosmetics;
using System.IO;
using TownOfUs;


namespace KyraMod;

[BepInPlugin(Id, "Kyra Mod", Version)]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency("mira.api")]
[BepInDependency("auavengers.tou.mira", BepInDependency.DependencyFlags.SoftDependency)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class KyraModPlugin : BasePlugin, IMiraPlugin
{
    public string GetAbbreviatedModName() =>
        $"<b><color=#4208A8>Kyra</color></b>";

    public const string Id = "com.kyradev.mod";
    public const string Version = "0.0.1-alpha-cosmeticonly";
    
    public Harmony Harmony { get; } = new(Id);
    public string OptionsTitleText => "Kyra Mod";
    public new ManualLogSource Log => base.Log;


    public ConfigFile GetConfigFile() => Config;
    public static string BasePath { get; } = Path.Combine(Paths.GameRootPath, "CorsacCosmetics");
    public static string BundlePath { get; } = Path.Combine(BasePath, "Bundles");
    
    public override void Load()
    {
        ReactorVersionShower.TextUpdated += OnCreditsUpdated;
        MainMenuPatch.Register();
        PluginCompat.QueueBundleDownload("https://github.com/Cryodev1/Milktopia-Cosmetics/raw/refs/heads/main/Milktopia.ccb");
        Harmony.PatchAll();
    }

    private void OnCreditsUpdated(TextMeshPro text)
    {
        text.text = text.text.Replace("<color=#f00><noparse>Kyra", "<color=#4208A8><noparse>Kyra");
        Log.LogInfo(text.text);
    }
}
