using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Numerics;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Scripts")]
    public PlayerManager playerManager;


    [Header("Characters data")]
    public CharacterData[] characterData;
    public float characterReputation;
    public TextMeshProUGUI reputationLabel;


    [Header("Type of final")]
    //Basicamente, representará los 5 finales de que tenemos:
    //0 será victoria, 1 será perder por tiempo, 2 será paro cardíaco, 3 será atropellado y 4 será perder tu reputación
    public int final;


    [Header("Timer")]
    public TextMeshProUGUI timerLabel;
    public float time;
    public Image timerFill;
    float maxFill;


    [Header("Timer")]
    public TextMeshProUGUI moneyLabel;
    public float money;




    private void Start()
    {
        characterReputation = characterData[playerManager.selectedCharacter].reputation;
        maxFill = time;
    }


    void Update()
    {
        reputationLabel.text = characterReputation.ToString();
        CountDown();
        NoReputation();
        moneyLabel.text = Mathf.Floor(money).ToString();
    }


    private void CountDown()
    {
        time -= Time.deltaTime;

        if (time < 0)
        {
            time = 0;
            TimeOver();
        }

        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        timerLabel.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        timerFill.fillAmount = time / maxFill;
    }


    public void GameOver()
    {
        PlayerPrefs.SetInt("final", final);
        SceneManager.LoadScene("Final");
    }


    public void Win()
    {
        final = 0;
        GameOver();
    }


    public void TimeOver()
    {
        final = 1;
        GameOver();
    }


    public void HeartAttack()
    {
        final = 2;
        GameOver();
    }

    public void RunOver()
    {
        final = 3;
        GameOver();
    }

    public void NoReputation()
    {
        if (characterReputation <= 0)
        {
            final = 4;
            GameOver();
        }
    }




    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("pickUp"))
    //    {
    //        punts++;
    //        other.gameObject.SetActive(false);
    //        audio.Play();
    //        Debug.Log(numPickups);
    //        SetContador();
    //        gestor.CogerMonedas();
    //    }
        //    if (other.CompareTag("lava"))
        //    {
        //        morir = true;
        //        Debug.Log("caca");
        //        gestor.MuerteLablel();
        //    }
        //}

    }
