using UnityEngine;
using System;

public class EcholocationPulse : MonoBehaviour
{
    public static Action OnPulse;

    public void EmitPulse()
    {
        OnPulse?.Invoke();
        GetComponent<EchoReturnSystem>()?.EmitEcho();

    }
}
