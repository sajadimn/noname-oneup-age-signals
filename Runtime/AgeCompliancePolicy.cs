using System;
using UnityEngine;

public class AgeCompliancePolicy : MonoBehaviour
{
    [SerializeField] private GameObject chatFeature;
    [SerializeField] private GameObject unapprovedNewFeature;

    public static AgeCompliancePolicy Instance { get; private set; }
    public static event Action<bool> PersonalizedAdsAllowedChanged;
    public static event Action AgeCheckRequested;

    private int retryAttempt;
    private bool ageCheckRequested;
    private bool ageCheckShown;
    private DateTime? pausedAt;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        AgeSignalsConfigs.Load();
        AgeSignalsService.Instance.Completed += Apply;
        AgeSignalsService.Instance.Failed += OnFailed;
        AgeSignalsService.Instance.Check();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (AgeSignalsService.Instance == null) return;
        AgeSignalsService.Instance.Completed -= Apply;
        AgeSignalsService.Instance.Failed -= OnFailed;
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            pausedAt = DateTime.UtcNow;
            return;
        }

        if (pausedAt == null) return;
        double away = (DateTime.UtcNow - pausedAt.Value).TotalSeconds;
        pausedAt = null;
        if (away < AgeSignalsConfigs.Load().recheckAfterPauseSeconds) return;
        CancelInvoke(nameof(Retry));
        retryAttempt = 0;
        AgeSignalsService.Instance.Check();
    }

    public bool TakeAgeCheckRequest()
    {
        if (!ageCheckRequested) return false;
        ageCheckRequested = false;
        ageCheckShown = true;
        return true;
    }

    private void Apply(AgeSignalsPayload result)
    {
        CancelInvoke(nameof(Retry));
        retryAttempt = 0;
        switch (result.status)
        {
            case "SUPERVISED":
                EnableMinorSafeMode();
                break;
            case "PENDING":
            case "DENIED":
                EnableMinorSafeMode();
                SetSignificantChangeEnabled(false);
                break;
            case "UNKNOWN":
                EnableConservativeMode();
                break;
            case "VERIFIED":
            case "DECLARED":
                ApplyAgeBand(result.ageLower, result.ageUpper);
                break;
            case "NULL_OR_NOT_APPLICABLE":
            default:
                ApplyNeutralPrivacySafeMode();
                break;
        }
    }

    private void OnFailed(AgeSignalsErrorPayload error)
    {
        ApplyTemporarySafeDefaults();
        ScheduleRetryWithBackoff();
    }

    private void ScheduleRetryWithBackoff()
    {
        if (retryAttempt >= RetryPolicy.MaxAttempts) return;
        float delay = RetryPolicy.DelayForAttempt(retryAttempt);
        retryAttempt++;
        Invoke(nameof(Retry), delay);
    }

    private void Retry()
    {
        AgeSignalsService.Instance?.Check();
    }

    private void EnableMinorSafeMode()
    {
        SetPersonalizedAdsAllowed(false);
        if (chatFeature != null) chatFeature.SetActive(false);
    }

    private void EnableConservativeMode()
    {
        SetPersonalizedAdsAllowed(false);
        if (ageCheckShown || ageCheckRequested) return;
        ageCheckRequested = true;
        AgeCheckRequested?.Invoke();
    }

    private void ApplyTemporarySafeDefaults() => SetPersonalizedAdsAllowed(false);
    private void ApplyNeutralPrivacySafeMode() => SetPersonalizedAdsAllowed(true);
    private void SetSignificantChangeEnabled(bool value) {
        if (unapprovedNewFeature != null) unapprovedNewFeature.SetActive(value);
    }
    private void ApplyAgeBand(int lower, int upper) {
        if (upper > 0 && upper < 18) EnableMinorSafeMode();
        else SetPersonalizedAdsAllowed(true);
    }
    private void SetPersonalizedAdsAllowed(bool allowed) {
        PersonalizedAdsAllowedChanged?.Invoke(allowed);
    }
}
