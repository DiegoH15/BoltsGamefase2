using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class BoltGameManager : MonoBehaviour
{
    public static BoltGameManager Instance;
    public Bolt[] bolts;

    public TextMeshProUGUI txtPhase;
    public TextMeshProUGUI txtProgress;
    public TextMeshProUGUI txtMessage;
    public Button btnRestart;

    public float demoDelay = 0.8f;

    private int nextExpected = 1;
    public bool playerCanClick = false;

    void Awake() => Instance = this;

    void Start()
    {
        btnRestart.gameObject.SetActive(false);
        StartCoroutine(PlayDemo());
    }

    IEnumerator PlayDemo()
    {
        playerCanClick = false;
        if (txtPhase != null) txtPhase.text = "LOOK AT THE ORDER";
        if (txtMessage != null) txtMessage.text = "";
        if (txtProgress != null) txtProgress.text = "";

        yield return new WaitForSeconds(1f);

        for (int order = 1; order <= 8; order++)
        {
            Bolt b = GetBoltByOrder(order);

            b.SetState("demo");
            yield return new WaitForSeconds(demoDelay);
            b.SetState("idle");
        }

        yield return new WaitForSeconds(0.5f);
        StartGame();
    }

    void StartGame()
    {
        nextExpected = 1;
        playerCanClick = true;

        if (txtPhase != null) txtPhase.text = "¡YOUR TURN!";
        if (txtMessage != null) txtMessage.text = "CLICK THE NUTS IN ORDER";
        if (txtProgress != null) txtProgress.text = "NUTS: 0 / 8";
    }

    public void TryTighten(Bolt bolt)
    {
        if (!playerCanClick) return;

        if (bolt.correctOrder == nextExpected)
        {
            bolt.MarkDone();
            nextExpected++;

            if (nextExpected > 8)
            {
                playerCanClick = false;
                if (txtPhase != null) txtPhase.text = "¡CONGRATULATIONS!";
                if (txtMessage != null) txtMessage.text = "¡ALL NUTS TIGHTENED!";
                if (btnRestart != null) btnRestart.gameObject.SetActive(true);
            }
            else
            {
                if (txtMessage != null) txtMessage.text = "¡CORRECT!";
                UpdateUI();
            }
        }
        else
        {
            bolt.SetState("wrong");
            if (txtMessage != null) txtMessage.text = $"¡INCORRECT! TOUCH THE NUT {nextExpected}";
        }
    }

    void UpdateUI()
    {
        if (txtProgress != null)
            txtProgress.text = $"NUTS: {nextExpected - 1} / 8";
    }

    Bolt GetBoltByOrder(int order)
    {
        foreach (var b in bolts)
            if (b.correctOrder == order) return b;
        return null;
    }

    public void Restart()
    {
        nextExpected = 1;
        playerCanClick = false;
        if (btnRestart != null) btnRestart.gameObject.SetActive(false);

        foreach (var b in bolts)
        {
            b.tightened = false;
            b.SetState("idle");
        }

        StartCoroutine(PlayDemo());
    }
}