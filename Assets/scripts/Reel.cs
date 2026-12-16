using UnityEngine;

public class Reel : MonoBehaviour
{
    public float speed = 8f;
    public float gap = 0.05f;
    public bool spinning;

    Transform[] symbols;
    float spacing;

    void Awake()
    {
        symbols = new Transform[transform.childCount];
        float tallest = 0f;
        for (int i = 0; i < symbols.Length; i++)
        {
            symbols[i] = transform.GetChild(i);
            SpriteRenderer sr = symbols[i].GetComponent<SpriteRenderer>();
            if (sr != null) tallest = Mathf.Max(tallest, sr.bounds.size.y);
        }

        spacing = tallest + gap;
        float loop = spacing * symbols.Length;
        for (int i = 0; i < symbols.Length; i++)
        {
            float y = i * spacing;
            if (y >= loop / 2f) y -= loop;

            Vector3 p = symbols[i].localPosition;
            p.x = 0f;
            p.y = y;
            symbols[i].localPosition = p;
        }
    }

    void Update()
    {
        if (!spinning) return;

        float loop = spacing * symbols.Length;

        foreach (Transform s in symbols)
        {
            Vector3 p = s.localPosition;
            p.y -= speed * Time.deltaTime;
            if (p.y < -loop / 2f) p.y += loop;
            s.localPosition = p;
        }
    }

    [ContextMenu("Start Spin")]
    public void StartSpin()
    {
        spinning = true;
    }

    [ContextMenu("Stop Spin")]
    public void StopSpin()
    {
        SnapTo(symbols[Random.Range(0, symbols.Length)]);
    }

    public void StopSpinOn(string nameContains)
    {
        foreach (Transform s in symbols)
        {
            string spriteName = s.GetComponent<SpriteRenderer>().sprite.name.ToLower();
            if (spriteName.Contains(nameContains))
            {
                SnapTo(s);
                return;
            }
        }
        StopSpin();
    }

    void SnapTo(Transform chosen)
    {
        spinning = false;
        float loop = spacing * symbols.Length;
        float shift = -chosen.localPosition.y;

        foreach (Transform s in symbols)
        {
            Vector3 p = s.localPosition;
            p.y += shift;
            if (p.y >= loop / 2f) p.y -= loop;
            if (p.y < -loop / 2f) p.y += loop;
            s.localPosition = p;
        }
    }

    public string GetCenterSymbolName()
    {
        Transform closest = symbols[0];
        foreach (Transform s in symbols)
            if (Mathf.Abs(s.localPosition.y) < Mathf.Abs(closest.localPosition.y))
                closest = s;

        return closest.GetComponent<SpriteRenderer>().sprite.name;
    }
}