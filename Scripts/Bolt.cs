using UnityEngine;

public class Bolt : MonoBehaviour
{
    public int correctOrder;
    public bool tightened = false;

    private Renderer rend;
    private Animator anim;
    private bool clicking = false;
    
    void Awake()
    {
        rend = GetComponent<Renderer>();
        anim = GetComponent<Animator>(); 
        tightened = false;
        SetState("idle");
    }

    void OnMouseDown()
    {
        if (clicking) return;
        if (!tightened && BoltGameManager.Instance.playerCanClick)
        {
            clicking = true;
            BoltGameManager.Instance.TryTighten(this);
            Invoke(nameof(ResetClicking), 0.3f);
        }
    }

    void ResetClicking() => clicking = false;

    public void SetState(string state)
    {
        switch (state)
        {
            case "idle": rend.material.color = Color.gray; break;
            case "demo": rend.material.color = new Color(1f, 0.85f, 0f); break;
            case "correct": rend.material.color = Color.green; break;
            case "wrong":
                rend.material.color = Color.red;
                Invoke(nameof(ResetColor), 0.4f);
                break;
        }
    }

    void ResetColor() => SetState(tightened ? "correct" : "idle");

    public void MarkDone()
    {
        tightened = true;
        SetState("correct");

        if (anim != null)
            anim.SetTrigger("Tighten");
    }
}
