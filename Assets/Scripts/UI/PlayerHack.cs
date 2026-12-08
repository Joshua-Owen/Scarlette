using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum HackResult { Valid, Partial, Invalid }

public class PlayerHack : MonoBehaviour
{
    [SerializeField] PlayerInputs playerInputs;
    [SerializeField] PlayerHackController controller;
    
    public PlayerInputs Inputs => playerInputs;
    public PlayerHackController HackController => controller;
    public GameObject HackUI;
    public Slider timerBar;
    public Transform sequenceContainer, comboListContainer;
    public Image sequenceBG, combosBG;
    [SerializeField] GameObject arrowIconPrefab, comboRowPrefab;
    [SerializeField] Sprite[] arrowSprites = new Sprite[4];

    public float comboValidSeconds = .8f, comboInvalidSeconds = 1.5f, comboPartialSeconds = 1f;
    public int maxSequenceLength = 8;
    public bool isShowingResult;

    Coroutine resultRoutine;
    Color sequenceBGBase, combosBGBase;

    void Awake()
    {
        sequenceBGBase = sequenceBG.color;
        combosBGBase = combosBG.color;
        timerBar.minValue = 0f;
        timerBar.maxValue = controller.inputTimeLimit;
    }

    // Called every frame from HackState.Update
    public void HandleHackValidation()
    {
        if (isShowingResult) return;

        if (controller.TickTimer()) { ShowResult(HackResult.Invalid); return; }
        timerBar.value = controller.TimeLeft;

        char? dir = ReadDirection();
        if (dir.HasValue)
        {
            controller.AddDirection(dir.Value);
            AddArrow(dir.Value, sequenceContainer);

            if (!controller.HasPrefixMatch()) { ShowResult(HackResult.Invalid); return; }
            RefreshComboList(Color.lightBlue);
        }

        if (controller.SequenceLength == 0) return;

        bool confirm = Inputs.HackConfirm;
        bool full = controller.SequenceLength >= maxSequenceLength;
        if (!confirm && !full) return;

        string ability = controller.FindAbility();
        if (ability != null)
        {
            controller.currentTarget.ExecuteAbility(ability);
            ShowResult(HackResult.Valid); 
            
        }
        else
        {
            // Full but not a match can never succeed, so fail instead of sitting on yellow
            ShowResult(full ? HackResult.Invalid : HackResult.Partial);
        }
    }

    void ShowResult(HackResult result)
    {
        if (resultRoutine != null) StopCoroutine(resultRoutine);
        resultRoutine = StartCoroutine(ResultRoutine(result));
    }

    IEnumerator ResultRoutine(HackResult result)
    {
        isShowingResult = true;
        controller.StopTimer();
        timerBar.value = controller.inputTimeLimit;

        (Color colour, float time) = result switch
        {
            HackResult.Valid   => (Color.green,  comboValidSeconds),
            HackResult.Partial => (Color.yellow, comboPartialSeconds),
            _                  => (Color.red,    comboInvalidSeconds),
        };

        TintArrows(sequenceContainer, colour);
        RefreshComboList(result == HackResult.Valid ? Color.softBlue : colour);
        var bg = new Color(colour.r, colour.g, colour.b, .5f);
        sequenceBG.color = bg;
        if (result == HackResult.Invalid) combosBG.color = bg;

        yield return new WaitForSeconds(time);

        sequenceBG.color = sequenceBGBase;
        combosBG.color = combosBGBase;
        isShowingResult = false;

        if (result == HackResult.Partial)
        {
            TintArrows(sequenceContainer, Color.white);
            RefreshComboList(Color.lightBlue);
        }
        else
        {
            controller.ClearSequence();
            ClearSequenceUI(sequenceContainer);
            RefreshComboList(Color.white);
        }
    }

    // Stateless: the whole combo list is redrawn from the current sequence
    void RefreshComboList(Color matchColour)
    {
        string current = controller.CurrentSequence;

        foreach (Transform t in comboListContainer)
        {
            var row = t.GetComponent<HackComboRow>();
            if (row == null) continue;

            string seq = row.Sequence;
            int matched = 0;
            while (matched < current.Length && matched < seq.Length && seq[matched] == current[matched])
                matched++;

            for (int i = 0; i < seq.Length; i++)
            {
                Color c = i < matched ? matchColour
                        : (i == matched && i < current.Length) ? Color.red
                        : Color.white;
                row.HighlightArrow(i, c);
            }
        }
    }

    public void ShowComboListUI()
    {
        var target = controller.currentTarget;
        if (target == null) return;

        foreach (var combo in target.Data.combinations)
        {
            var row = Instantiate(comboRowPrefab, comboListContainer).GetComponent<HackComboRow>();
            row.SetSequence(combo.sequence);
            row.AbilityName.text = combo.abilityName;
            foreach (char c in combo.sequence) AddArrow(c, row.ArrowContainer);
        }
        RefreshComboList(Color.white);
    }

    void AddArrow(char dir, Transform container)
    {
        int index = "^v<>".IndexOf(dir);
        if (index < 0) return;
        Instantiate(arrowIconPrefab, container).GetComponent<Image>().sprite = arrowSprites[index];
    }

    void TintArrows(Transform container, Color c)
    {
        foreach (Transform a in container) a.GetComponent<Image>().color = c;
    }

    public void ClearSequenceUI(Transform container)
    {
        foreach (Transform child in container) Destroy(child.gameObject);
    }

    char? ReadDirection()
    {
        Vector2 d = Inputs.HackInput;
        if (d.x != 0 && d.y != 0) return null;           // ignore diagonals
        if (d.x != 0) return d.x > 0 ? '>' : '<';
        if (d.y != 0) return d.y > 0 ? '^' : 'v';
        return null;
    }
}