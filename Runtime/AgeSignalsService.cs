using System;
using UnityEngine;

public class AgeSignalsService : MonoBehaviour
{
    public static AgeSignalsService Instance { get; private set; }
    public event Action<AgeSignalsPayload> Completed;
    public event Action<AgeSignalsErrorPayload> Failed;

    public static AgeSignalsService Create()
    {
        if (Instance != null)
            return Instance;

        GameObject host = new GameObject(nameof(AgeSignalsService));
        AgeSignalsService service = host.AddComponent<AgeSignalsService>();
        host.AddComponent<AgeCompliancePolicy>();
        return service;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Check()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using var bridge = new AndroidJavaClass(
                "com.noname.oneup.agesignals.AgeSignalsBridge");
            bridge.CallStatic(
                "checkAgeSignals",
                gameObject.name,
                nameof(OnAgeSignalsSuccess),
                nameof(OnAgeSignalsError));
        }
        catch (Exception ex)
        {
            OnAgeSignalsError(JsonUtility.ToJson(new AgeSignalsErrorPayload {
                code = "BRIDGE_EXCEPTION", message = ex.Message
            }));
        }
#else
        OnAgeSignalsError(JsonUtility.ToJson(new AgeSignalsErrorPayload {
            code = "UNSUPPORTED_PLATFORM", message = "Android runtime required"
        }));
#endif
    }

    public void OnAgeSignalsSuccess(string json)
    {
        var payload = JsonUtility.FromJson<AgeSignalsPayload>(json);
        Completed?.Invoke(payload);
    }

    public void OnAgeSignalsError(string json)
    {
        var payload = JsonUtility.FromJson<AgeSignalsErrorPayload>(json);
        Failed?.Invoke(payload);
    }
}
