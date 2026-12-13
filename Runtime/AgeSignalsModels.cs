using System;

[Serializable]
public class AgeSignalsPayload
{
    public string status;
    public int ageLower;
    public int ageUpper;
    public string installId;
    public long mostRecentApprovalEpochMs;
}

[Serializable]
public class AgeSignalsErrorPayload
{
    public string code;
    public string message;
}

public enum AgeComplianceMode
{
    Standard,
    MinorSafe,
    SignificantChangePending,
    SignificantChangeDenied,
    UnknownApplicableRegion,
    NotApplicableOrNotShared,
    TemporaryFailure
}
