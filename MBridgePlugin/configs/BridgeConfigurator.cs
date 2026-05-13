using PluginConfig.API;
using PluginConfig.API.Decorators;
using PluginConfig.API.Fields;
using PluginConfig.API.Functionals;
using UnityEngine;

namespace MauriceBridge;

public static class BridgeConfigurator
{
    
    public static BoolField welcomeMessageShown;

    public static ButtonField joinDC;

    public static PluginConfigurator CreateConfigurator()
    {
        PluginConfigurator config = PluginConfigurator.Create("Maurice Bridge", MyPluginInfo.PLUGIN_GUID);

        ConfigSpace gap1 = new(config.rootPanel,15f);

        welcomeMessageShown = new(config.rootPanel,"Welcome Message Already Shown","welcome_shown",false);
        
        ConfigSpace gap8 = new(config.rootPanel,15f);

        ConfigHeader discordInfo = new(config.rootPanel,"Join my discord for sneak peeks,devlogs,and the possibility to test my mods early ! !",20,TMPro.TextAlignmentOptions.Left);
        joinDC = new(config.rootPanel,"Join my Discord","joinDC");
        ConfigSpace gap1000 = new(config.rootPanel,15f);

        joinDC.onClick += OpenDiscord;

        config.postConfigChange += UpdateGlobalConfig;
        UpdateGlobalConfig();

        AssetBundle bundle = BundleTool.Load("bridge.bundle");
        Texture2D tex = (Texture2D)bundle.LoadAsset("Assets/bridge.png");
        config.icon = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100.0f);
        bundle.Unload(false);

        return config;
    }

    static void UpdateGlobalConfig()
    {
        
    }

    static void OpenDiscord()
    {
        System.Diagnostics.Process.Start("http://discord.gg/pVdr9e6hZ8");
    }
}