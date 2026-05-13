using UnityEngine;

namespace MauriceBridge;

public class woah : MonoBehaviour
{
    void clearhud()
    {
        MonoSingleton<HudMessageReceiver>.Instance.ClearMessage();
        Destroy(gameObject);
    }
}