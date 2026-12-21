using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public int score;
    public Text txt_score;
    void Start()
    {
        score=PlayerPrefs.GetInt("Score",0);

    }

    // Update is called once per frame
    void Update()
    {
        txt_score.text=PlayerPrefs.GetInt("Score",0).ToString();
    }

    public void AddScore()
    {
        score++;
        PlayerPrefs.SetInt("Score",score);
    }
}
