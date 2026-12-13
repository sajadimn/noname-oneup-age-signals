using UnityEngine;

[CreateAssetMenu(menuName = "OneUp/AgeSignals/AgeSignalsConfigs", fileName = FileName)]
public class AgeSignalsConfigs : ScriptableObject
{
    public const string FileName = "AgeSignalsConfigs";
    public const float DefaultRecheckAfterPauseSeconds = 3600f;

    public float recheckAfterPauseSeconds = DefaultRecheckAfterPauseSeconds;

    private static AgeSignalsConfigs loaded;

    public static AgeSignalsConfigs Load()
    {
        if (loaded == null)
            loaded = Resources.Load<AgeSignalsConfigs>(FileName);
        if (loaded == null)
            loaded = CreateInstance<AgeSignalsConfigs>();
        return loaded;
    }
}
