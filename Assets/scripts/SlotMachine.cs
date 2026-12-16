using System.Collections;
using UnityEngine;

public class SlotMachine : MonoBehaviour
{
    [Header("Reels and lever")]
    public Reel[] reels;
    public Lever lever;
    public float spinTime = 6f;
    public float stopGap = 0.4f;

    [Header("Rules")]
    public int startingPoints = 100;
    public int spinCost = 20;
    public int winTarget = 500;
    public int cherryPayout = 10;
    public int bellPayout = 50;
    public int sevenPayout = 100;

    [Header("Fairness")]
    public int pityAfterLosses = 4;

    int points;
    int totalWon;
    int lossStreak;
    bool pityUsed;
    string message = "";
    string endMessage = "";
    bool busy;
    bool gameOver;
    GUIStyle style;

    void Start()
    {
        RestartGame();
    }

    void RestartGame()
    {
        points = startingPoints;
        totalWon = 0;
        lossStreak = 0;
        pityUsed = false;
        busy = false;
        gameOver = false;
        endMessage = "";
        message = "Pull the lever!";
    }

    public void Spin()
    {
        if (busy || gameOver) return;
        if (points < spinCost) return;

        points -= spinCost;
        busy = true;
        message = "";
        StartCoroutine(SpinRoutine());
    }

    IEnumerator SpinRoutine()
    {
        bool forceBells = !pityUsed && lossStreak >= pityAfterLosses;

        lever.PullDown();
        foreach (Reel r in reels) r.StartSpin();

        float firstStop = Mathf.Max(0f, spinTime - stopGap * (reels.Length - 1));
        yield return new WaitForSeconds(firstStop);

        for (int i = 0; i < reels.Length; i++)
        {
            if (forceBells) reels[i].StopSpinOn("symbol3");
            else reels[i].StopSpin();

            if (i < reels.Length - 1) yield return new WaitForSeconds(stopGap);
        }

        lever.ReleaseUp();

        string a = Friendly(reels[0].GetCenterSymbolName());
        string b = Friendly(reels[1].GetCenterSymbolName());
        string c = Friendly(reels[2].GetCenterSymbolName());
        Debug.Log(a + " | " + b + " | " + c);

        int payout = GetPayout(a, b, c);
        points += payout;
        totalWon += payout;

        if (forceBells)
        {
            pityUsed = true;
            Debug.Log("Guaranteed triple bell given");
        }
        if (payout > 0) lossStreak = 0;
        else lossStreak++;

        string result = payout > 0 ? "You won " + payout + "!" : "No win";
        message = a + " | " + b + " | " + c + "  -  " + result;

        busy = false;
        CheckGameEnd();
    }

    int GetPayout(string a, string b, string c)
    {
        if (a == b && b == c)
        {
            if (a == "Cherry") return cherryPayout;
            if (a == "Bell")   return bellPayout;
            if (a == "Seven")  return sevenPayout;
        }
        return 0;
    }

    [ContextMenu("Test Seven Payout")]
    void TestSeven()
    {
        string s = Friendly("slot-symbol1_0");
        int p = GetPayout(s, s, s);
        points += p;
        totalWon += p;
        message = s + " x3 -> payout " + p;
    }

    void CheckGameEnd()
    {
        if (points >= winTarget)
        {
            gameOver = true;
            endMessage = "YOU WIN!";
        }
        else if (points < spinCost)
        {
            gameOver = true;
            endMessage = "YOU LOST";
        }
    }

    string Friendly(string spriteName)
    {
        string n = spriteName.ToLower();
        if (n.Contains("symbol1") || n.Contains("seven")) return "Seven";
        if (n.Contains("symbol2") || n.Contains("cherry")) return "Cherry";
        if (n.Contains("symbol3") || n.Contains("bell")) return "Bell";
        return "Unknown(" + spriteName + ")";
    }

    void OnGUI()
    {
        float w = Screen.width;
        float h = Screen.height;
        float k = h / 720f;
        int normal = Mathf.RoundToInt(40 * k);
        int huge = Mathf.RoundToInt(110 * k);

        DrawText(new Rect(30 * k, 20 * k, 700 * k, 60 * k), "Points: " + points, normal, TextAnchor.MiddleLeft);
        DrawText(new Rect(30 * k, 75 * k, 700 * k, 60 * k), "Total won: " + totalWon, normal, TextAnchor.MiddleLeft);
        DrawText(new Rect(0, h - 90 * k, w, 60 * k), message, normal, TextAnchor.MiddleCenter);

        if (!gameOver) return;

        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.75f);
        GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
        GUI.color = old;

        DrawText(new Rect(0, h * 0.2f, w, 160 * k), endMessage, huge, TextAnchor.MiddleCenter);
        DrawText(new Rect(0, h * 0.2f + 160 * k, w, 70 * k), "Total won: " + totalWon, normal, TextAnchor.MiddleCenter);

        GUI.skin.button.fontSize = normal;
        if (GUI.Button(new Rect(w / 2f - 150 * k, h * 0.62f, 300 * k, 90 * k), "RESTART"))
            RestartGame();
    }

    void DrawText(Rect r, string text, int size, TextAnchor anchor)
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontStyle = FontStyle.Bold;
        }
        style.fontSize = size;
        style.alignment = anchor;

        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);
        style.normal.textColor = Color.white;
        GUI.Label(r, text, style);
    }
}