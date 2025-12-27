using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_gm : MonoBehaviour
{
    public GameObject LoseUI;
    public GameObject ScoreUI;
    public Text Score_text;
    public int score;
    void Start()
    {
        LoseUI.SetActive(false);
        ScoreUI.SetActive(true);
        StartCoroutine(get_score());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoseUI_show()
    {
        LoseUI.SetActive(true);
    }
    IEnumerator get_score()
    {
        score += 1;
        Score_text.text = "Score : " + score;
        yield return new WaitForSeconds(0.7f);
        StartCoroutine(get_score());
        ;
    }
}
