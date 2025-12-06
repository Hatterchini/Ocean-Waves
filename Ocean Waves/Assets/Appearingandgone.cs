using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;

public class AppearingandGone : MonoBehaviour
{
    public GameObject Eyes;
    public TextMeshProUGUI test;
    public float time;
    public int seconds;
    public float LowtaperFade = 2.0f;
    private void Start()
    {
        if(test != null)
        {
            homosexual("Start script");
        }
    }
    // Start is called before the first frame update
    public void homosexual(string newtext) {
        {
            if (test != null)
            {
                test.text = newtext; // Change the words
            }
            appear(); // Now run the standard fade logic above
        }
    }
    public void appear()
    {
        Eyes.SetActive(true);
       StartCoroutine(FadeUI(20f));

    }
    IEnumerator FadeUI(float delay)
    {
        CanvasGroup cg = Eyes.GetComponent<CanvasGroup>();
        if (cg == null) cg = Eyes.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        float timer = 0f;
        while(timer < LowtaperFade)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, timer / LowtaperFade);
            yield return null;
        }
        cg.alpha = 1f;
        yield return new WaitForSeconds(2f);
        Eyes.SetActive(false);
    }
}

