using UnityEngine;

public class RetryPolicy
{
    private static readonly float[] Delays = { 5f, 30f, 120f, 600f };
    public static float DelayForAttempt(int attempt) =>
        Delays[Mathf.Clamp(attempt, 0, Delays.Length - 1)];
    public static int MaxAttempts => Delays.Length;
}
