using System.Collections;
using UnityEngine;

public class Hit : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color OriginalColor;
    private Color FadedColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        OriginalColor = sr.color;
        FadedColor = new Color(OriginalColor.r, OriginalColor.g, OriginalColor.b, 0.5f);
        StartCoroutine(AlphaLerp());
    }

    public IEnumerator AlphaLerp()
    {
        for(float i = 0; i < 1.5f; i += Time.deltaTime)
        {
            sr.color = Color.Lerp(OriginalColor, FadedColor, i / 1.5f);
            yield return null;
        }
    }

    public void OnMouseDown()
    {
        Debug.Log("Hit");
    }
}
