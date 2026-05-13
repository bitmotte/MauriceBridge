using System;
using System.Linq;
using System.Threading;
using HarmonyLib;
using ULTRAKILL.Enemy;
using UnityEngine;

namespace MauriceBridge;

[HarmonyPatch(typeof(MaliciousFace), "Start")]
public class KillMeKillMeComeOnPatch : MonoBehaviour
{
    static void Postfix(MaliciousFace __instance)
    {
        foreach (KillMeKillMeComeOn killMeKillMeComeOn in __instance.transform.parent.GetComponentsInChildren<KillMeKillMeComeOn>())
        {
            Destroy(killMeKillMeComeOn.gameObject);
        }
    }
}

[HarmonyPatch(typeof(MaliciousFace), "HandleCollision")]
[HarmonyPriority(1000)]
public class PhysicalPatch : MonoBehaviour
{
    static void Postfix(MaliciousFace __instance)
    {
        if(Store.baller) {return;}
        Store.corpse = __instance.gameObject;
    }
}

[HarmonyPatch(typeof(EnemyInfoPage), "Start")]
public class BestiaryIcon : MonoBehaviour
{
    static bool Prefix(EnemyInfoPage __instance)
    {
        //if(GlobalConfig.bestiaryIconAlreadyEdited) {return;}

        AssetBundle bundle = BundleTool.Load("bridge.bundle");

        SpawnableObject[] newBestiary = [];
        foreach (SpawnableObject obj in __instance.objects.enemies)
        {
            if(obj.objectName == "Malicious Face")
            {
                SpawnableObject spawnable = (SpawnableObject)ScriptableObject.CreateInstance("SpawnableObject");
                if(Store.legger == true)
                {
                    spawnable = (SpawnableObject)bundle.LoadAsset("Assets/Bridge/Bestiary/ObjLegger.asset");
                }
                if(Store.armer == true)
                {
                    spawnable = (SpawnableObject)bundle.LoadAsset("Assets/Bridge/Bestiary/ObjArmer.asset");
                }
                if(Store.legger == true && Store.armer == true)
                {
                    spawnable = (SpawnableObject)bundle.LoadAsset("Assets/Bridge/Bestiary/ObjLegArm.asset");
                }
                if(Store.legger == false && Store.armer == false)
                {
                    bundle.Unload(false);
                    return true;
                }
                
                SetupResource.FixShader(spawnable.preview);

                obj.gridIcon = spawnable.gridIcon;
                obj.preview = spawnable.preview;
                
                spawnable.gameObject.AddComponent<KillMeKillMeComeOn>();
                spawnable.gameObject.transform.parent = obj.gameObject.transform;

                obj.description = spawnable.description;
            }
            newBestiary = [.. newBestiary, obj];
        }
        __instance.objects.enemies = newBestiary;

        //GlobalConfig.bestiaryIconAlreadyEdited = true;

        bundle.Unload(false);

        return true;
    }
}

[HarmonyPatch(typeof(SpawnMenu), "Awake")]
public class SandboxIcon : MonoBehaviour
{
    static bool Prefix(SpawnMenu __instance)
    {
        //if(GlobalConfig.bestiaryIconAlreadyEdited) {return;}

        AssetBundle bundle = BundleTool.Load("bridge.bundle");

        SpawnableObject[] newBestiary = [];
        foreach (SpawnableObject obj in __instance.objects.enemies)
        {
            if(obj.objectName == "Malicious Face")
            {
                SpawnableObject spawnable = (SpawnableObject)ScriptableObject.CreateInstance("SpawnableObject");
                if(Store.legger == true)
                {
                    spawnable = (SpawnableObject)bundle.LoadAsset("Assets/Bridge/Bestiary/ObjLegger.asset");
                }
                if(Store.armer == true)
                {
                    spawnable = (SpawnableObject)bundle.LoadAsset("Assets/Bridge/Bestiary/ObjArmer.asset");
                }
                if(Store.legger == true && Store.armer == true)
                {
                    spawnable = (SpawnableObject)bundle.LoadAsset("Assets/Bridge/Bestiary/ObjLegArm.asset");
                }
                if(Store.legger == false && Store.armer == false)
                {
                    bundle.Unload(false);
                    return true;
                }
                
                SetupResource.FixShader(spawnable.preview);

                obj.gridIcon = spawnable.gridIcon;
                obj.preview = spawnable.preview;

                spawnable.gameObject.AddComponent<KillMeKillMeComeOn>();
                spawnable.gameObject.transform.parent = obj.gameObject.transform;

                obj.description = spawnable.description;
            }

            newBestiary = [.. newBestiary, obj];
        }
        __instance.objects.enemies = newBestiary;

        //GlobalConfig.bestiaryIconAlreadyEdited = true;

        bundle.Unload(false);

        return true;
    }
}