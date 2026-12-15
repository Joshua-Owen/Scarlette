using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class CurrentStateText : MonoBehaviour
{
    [SerializeField] PlayerStateMachine playerStateMachine;
    public PlayerStateMachine StateMachine => playerStateMachine;
    TextMeshProUGUI text;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();

        if (playerStateMachine == null)
        {
            Debug.LogError("Player State Machine is not assigned.", this);
        }
    }

    void Update()
    {
        if (playerStateMachine == null)
        {
            text.text = "current state: unavailable";
            return;
        }

        var currentState = playerStateMachine.currentState;
        text.text = currentState == null
            ? "current state: initializing"
            : $"current state: {currentState}";
    }
}
