using System.Linq;
using System.Text;
using UnityEngine;

public class PlayerHackController : MonoBehaviour
{
    [SerializeField] PlayerController player;
    public float inputTimeLimit = 5f;
    public HackableObject currentTarget;

    readonly StringBuilder sequence = new StringBuilder();

    public string CurrentSequence => sequence.ToString();
    public int SequenceLength => sequence.Length;
    public float TimeLeft { get; private set; }
    public bool IsTimerRunning { get; private set; }

    void Awake() => TimeLeft = inputTimeLimit;

    public void SetCurrentTarget()
    {
        var t = player.TargetFndr.currentTarget;
        currentTarget = t != null ? t.GetComponentInParent<HackableObject>() : null;
    }

    public void AddDirection(char dir)
    {
        if (!IsTimerRunning) StartTimer();
        sequence.Append(dir);
    }

    public void ClearSequence()
    {
        sequence.Clear();
        StopTimer();
    }

    public bool HasPrefixMatch()
    {
        string s = CurrentSequence;
        return currentTarget.Data.combinations.Any(c => c.sequence.StartsWith(s));
    }

    public string FindAbility()
    {
        string s = CurrentSequence;
        var combo = currentTarget.Data.combinations.FirstOrDefault(c => c.sequence == s);
        return combo?.abilityName;   // works if combo is a class
    }

    public void StartTimer() { TimeLeft = inputTimeLimit; IsTimerRunning = true; }
    public void StopTimer()  { TimeLeft = inputTimeLimit; IsTimerRunning = false; }

    /// Returns true on the frame the timer runs out.
    public bool TickTimer()
    {
        if (!IsTimerRunning) return false;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft > 0f) return false;
        StopTimer();
        return true;
    }
}