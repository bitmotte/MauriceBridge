using UnityEngine;
using UnityEngine.SceneManagement;

namespace MauriceBridge;

public static class SceneUtility
{
    public static string sceneName;

    public static void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        sceneName = scene.name;
        if(sceneName == "" || sceneName == "Bootstrap" || sceneName == "241a6a8caec7a13438a5ee786040de32" || sceneName == "b3e7f2f8052488a45b35549efb98d902" || sceneName == "af7c99b8734890e4b95c7e11dc5d9e3d") {return;}
        if(BridgeConfigurator.welcomeMessageShown.value == true) {return;}

        BridgeConfigurator.welcomeMessageShown.value = true;

        GameObject closer = new("closer");
        woah woah = closer.AddComponent<woah>();
        woah.Invoke("clearhud",15f);
        MonoSingleton<HudMessageReceiver>.Instance.SendHudMessage("Hello ! Thank you for installing one of my Maurice mods .\nRemember to check the configs for extras !\n. . . Also the bestiary ! ! ! Thank You ! ! !",
        "","",3,false,false,false);
    }
}