using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

[System.Serializable]
public class Round
{
    public int[] roundSpawning;
    public float[] timeDiffs;
}

public class BeatSpawner : MonoBehaviour
{
    public GameObject beat;
    //enemy beat
    public GameObject enemyBeat;

    public Round[] roundArray;

    public Vector2[] spawningCords;
    public float timeBetweenPlayers;
    public float timeBetweenWaves;

    public float life;

    public BarController scoreBar;

    public GameObject playerIdle;
    public GameObject enemyIdle;
    public GameObject playerPlay;
    public GameObject enemyPlay;
    private Animator playerAnimator;
    private Animator enemyAnimator;
    private bool lost;

    public TextMeshProUGUI textHelp;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lost = false;
        playerAnimator = playerPlay.GetComponent<Animator>();
        enemyAnimator = enemyPlay.GetComponent<Animator>();
        life = 100;
        StartCoroutine("StartSpawn");
        scoreBar = GameObject.Find("HealthBar").GetComponent<BarController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (life > 0 && !lost)
        {
            scoreBar.UpdateScore(life);
        }
        else if (!lost)
        {
            lost = true;
            SingleMicrogameManager.MicrogameSingleton.triggerMicrogameEnd(false);
            scoreBar.UpdateScore(0);
        }
    }

    public System.Collections.IEnumerator StartSpawn()
    {
        for (int i = 0; i < roundArray.Length; i++)
        {
            //enemy stuff
            enemyIdle.SetActive(false);
            enemyPlay.SetActive(true);
            StartCoroutine("ShowText", "Watch!");
            for (int j = 0; j < roundArray[i].roundSpawning.Length; j++)
            {
                int indexs = roundArray[i].roundSpawning[j];
                GameObject newbeat = Instantiate(enemyBeat, spawningCords[indexs % 10], transform.rotation);
                newbeat.transform.SetParent(gameObject.transform);
                StartCoroutine("AnimateThat", enemyAnimator);
                Destroy(newbeat, 1.5f);
                if (indexs >= 10)
                {
                    newbeat = Instantiate(enemyBeat, spawningCords[indexs / 10 - 1], transform.rotation);
                    newbeat.transform.SetParent(gameObject.transform);
                    Destroy(newbeat, 1.5f);
                }

                if (roundArray[i].timeDiffs == new float[0])
                {
                    yield return new WaitForSeconds(1);
                }
                else
                {
                    yield return new WaitForSeconds(roundArray[i].timeDiffs[j]);
                }
            }
            StartCoroutine("EnemyStop");

            yield return new WaitForSeconds(timeBetweenPlayers);

            playerIdle.SetActive(false);
            playerPlay.SetActive(true);
            StartCoroutine("ShowText", "Repeat!");
            //player stuff
            for (int j = 0; j < roundArray[i].roundSpawning.Length; j++)
            {
                int indexd = roundArray[i].roundSpawning[j];
                GameObject newbeat = Instantiate(beat, spawningCords[indexd % 10], transform.rotation);
                newbeat.transform.SetParent(gameObject.transform);
                Destroy(newbeat, 2f);
                if (indexd >= 10)
                {
                    newbeat = Instantiate(beat, spawningCords[indexd / 10 - 1], transform.rotation);
                    newbeat.transform.SetParent(gameObject.transform);
                    Destroy(newbeat, 1.5f);
                }

                if (roundArray[i].timeDiffs == new float[0])
                {
                    yield return new WaitForSeconds(1);
                }
                else
                {
                    yield return new WaitForSeconds(roundArray[i].timeDiffs[j]);
                }
            }

            StartCoroutine("PlayerStop");
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private IEnumerator AnimateThat(Animator someAnimator)
    {
        yield return new WaitForSeconds(1.4f);
        someAnimator.SetTrigger("playNote");

    }
    private IEnumerator PlayerStop()
    {
        yield return new WaitForSeconds(1.5f);
        playerPlay.SetActive(false);
        playerIdle.SetActive(true);
    }

    private IEnumerator EnemyStop()
    {
        yield return new WaitForSeconds(1.5f);
        enemyPlay.SetActive(false);
        enemyIdle.SetActive(true);
    }

    private IEnumerator ShowText(string texts)
    {
        textHelp.gameObject.SetActive(true);
        textHelp.text = texts;
        yield return new WaitForSeconds(1);
        textHelp.gameObject.SetActive(false);
    }
}
