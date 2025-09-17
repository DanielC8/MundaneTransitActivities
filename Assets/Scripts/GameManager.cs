using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class GameManager : MonoBehaviour
{
    [SerializeField] private DialogueSet[] dialogueSets;
    public bool isTutorialMode = false;
    [SerializeField] private const float timeBetweenMicrogames = 4f;
    [SerializeField] private const float maxTimescale = 2.8f;
    //[SerializeField] private GameObject PostGameScreenCoverWithUI;
    private bool overallGameVictoryState, hasGameEnded = false;

    //public SpriteRenderer posterSpriteRenderer;//, inputTypeSpriteRenderer;
    public UnityEngine.UI.Image inputTypeImageElement, trainPosterElement;
    public TextMeshProUGUI gameVerbText, scoreAndLivesText, endScoreText, tutorialText;
    //public List<SpriteRenderer> trainSeatCharacterSpriteRenderers; //TODO: implement, perhaps replace with ui images
    public int score, lives, lineIndex, scoreForFinalMicrogame;
    private List<GameObject> microgamesList;
    //^last two of those set by external things probably
    public int microgameDifficultyLevel = 1;
    public static GameManager GMSingleton;
    public List<Sprite> inputTypeIcons, posters; //constant, the list of sprite icons for each input type
    public Animator trainDoorsAnim, trainTimerAnim, screenCoverUIAnim, tutorialAnim;
    public bool hasWonLastMicrogame;
    private EventReference trainOpen; // sound
    private EventReference trainClose; // sound
    private bool isUsingPosters;
    public Sprite getIconForInputType(SingleMicrogameManager.MicrogameInputType inputType)
    {
        switch (inputType)
        {
            case SingleMicrogameManager.MicrogameInputType.oneFinger:
                Debug.Log("one finger");
                return inputTypeIcons[0];
            case SingleMicrogameManager.MicrogameInputType.twoFinger:
                Debug.Log("two finger");
                return inputTypeIcons[1];
            case SingleMicrogameManager.MicrogameInputType.motion:
                Debug.Log("motion/gyro");
                return inputTypeIcons[2];
        }
        Debug.Log("wildcard");
        return inputTypeIcons[3]; //wildcard icon is used in any case where it's not the others 

    }
    public SubwayLine subwayLine;
    public bool isEndless = false;
    //TEMP STUFF
    public GameObject TEMP_testMicrogame;
    void Awake()
    {
        if (GMSingleton == null)
        {
            GMSingleton = this;
            lives = 4;
            score = 0;
        }
        else
        {
            Debug.LogWarning("attempted to create a gamemanager when one already exists. deleting the new one");
            Destroy(this.gameObject);
        }

    }
    void Update()
    {
        /*
        if (SingleMicrogameManager.MicrogameSingleton) { trainTimerAnim.SetFloat("MicrogameTimer", SingleMicrogameManager.MicrogameSingleton.timeLeft); }
        else { trainTimerAnim.SetFloat("MicrogameTimer", 20); }
        trainTimerAnim.SetBool("AreDoorsOpen", SingleMicrogameManager.isGameplayActive);
        */
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        trainOpen = RuntimeManager.PathToEventReference("event:/trainDoors/open");
        trainClose = RuntimeManager.PathToEventReference("event:/trainDoors/close");
        scoreAndLivesText.text = "♥x"+lives+"  "+score;
        inputTypeImageElement.enabled = (false);
        gameVerbText.enabled = false;
        //for testing
        if (LineInfoTransferBetweenScenes.lineInfoSingleton && LineInfoTransferBetweenScenes.lineInfoSingleton.selectedLine)
        {
            //get info from level select
            subwayLine = LineInfoTransferBetweenScenes.lineInfoSingleton.selectedLine;
            isEndless = LineInfoTransferBetweenScenes.lineInfoSingleton.isEndless && subwayLine.canPlayEndless; //if you somehow bug it to select endlesw when you shouldn't, we catch ya
            isTutorialMode = LineInfoTransferBetweenScenes.lineInfoSingleton.isTutorialMode;
            posters = subwayLine.posters;
            //clean up
            Destroy(LineInfoTransferBetweenScenes.lineInfoSingleton.gameObject);
            LineInfoTransferBetweenScenes.lineInfoSingleton = null;
        }
        else
        {
            isTutorialMode = lineIndex == -1;
        }
        
        tutorialText.enabled = isTutorialMode;
        if (!subwayLine) { trainDoorsAnim.SetTrigger("OpenDoors"); createNewMicrogame(TEMP_testMicrogame); SingleMicrogameManager.MicrogameSingleton.startMicrogame(); return; }
        //^test mode: open doors, instantiate and start microgame, that's it
        else
        {
            Debug.Log("not in test mode");

            posters = subwayLine.posters;
            microgamesList = subwayLine.microgamePrefabs;
            isUsingPosters = posters.Count > 0;
            trainPosterElement.enabled = isUsingPosters;
            if (isUsingPosters)
            {
                trainPosterElement.sprite = posters[Random.Range(0, posters.Count)];
            }

            if (!subwayLine.gameAndPosterOrderMatters)
            {
                microgamesList = microgamesList.OrderBy(x => Random.value).ToList();
                //this is supposedly extremely inefficient and not very random by computer random standards but it only runs oncea each time you go through the whole set
            }
            if (isTutorialMode)
            {
                tutorialAnim.SetBool("isDuringGameplay", false);
                StartCoroutine(postMicrogameDowntimeCoroutine());
            }
            else
            {
                prepForNextMicrogame(); 
            }
        }
    }

    // Update is called once per frame
    public void endLastMicrogame() //this is to be called by the microgame when the doors actually close to end it
    {
        //TODO set posters and ppl
        scoreAndLivesText.enabled = true;
        //Debug.Log(": posters and people");
        if (isUsingPosters)
        {
            trainPosterElement.sprite = posters[Random.Range(0, posters.Count)];
        }
        trainDoorsAnim.ResetTrigger("OpenDoors");
        trainDoorsAnim.SetTrigger("CloseDoors");
        
        RuntimeManager.PlayOneShot(trainClose, transform.position); // close sound triggered
        
        if (SingleMicrogameManager.MicrogameSingleton == null)
        {
            Debug.LogError("microgame singleton is already null, can't end it");
            return;
            //panic.
        }
        bool victoryState = SingleMicrogameManager.MicrogameSingleton.getCurrentWinState();
        hasWonLastMicrogame = victoryState;
        //win/loss sound goes here todo
        //if(victoryState) //play win sound
        trainDoorsAnim.SetBool("WonLastMicrogame", victoryState);
        if (!victoryState && !isTutorialMode)
        {
            lives--;
        }
        //logic explainer
        //if you have no lives, no score up
        //if it is the boss microgame (By two checks), then you have to win for your score to go up (blue inner parentheses)
        //if it is endless, the boss microgame check is overruled
        bool isBossTime = !isEndless && score > scoreForFinalMicrogame;
        if (lives > 0 && (!isBossTime || victoryState)) //for the final microgame, score only goes up on win. else, score goes up every microgame, win or lose, as long as its not your last
        {
            score++;

        }
        scoreAndLivesText.text = "♥x" + (!isTutorialMode ? lives.ToString() : "∞") + "  " + score.ToString();
        if (!isEndless && (SingleMicrogameManager.MicrogameSingleton.isFinalMicrogame||(isTutorialMode&&score>scoreForFinalMicrogame)) && (victoryState||isTutorialMode))
        {
            hasGameEnded = true;
            overallGameVictoryState = true;
            //TODO: winning
            Debug.Log("you win");
        }
        else if (lives <= 0)
        {
            hasGameEnded = true;
            overallGameVictoryState = false;
        }

        //TODO: update score text
        Debug.Log("did player win? " + victoryState);
        
        //SingleMicrogameManager.isGameplayActive = false; //not sure if this will causea problems or is needed so commented out for now
        Destroy(SingleMicrogameManager.MicrogameSingleton.gameObject, 0.25f); //delay for doors to close fully
        trainTimerAnim.SetFloat("MicrogameTimer", 20);
        SingleMicrogameManager.MicrogameSingleton = null; //resets to be set by  a new microgame
                                                          //anims and sounds for win/loss on the train
        StartCoroutine(postMicrogameDowntimeCoroutine()); 
    }
    IEnumerator postMicrogameDowntimeCoroutine() 
    {
        
        Debug.Log("pause after last microgame for music/sfx for win/loss");
        
        
        
        //boss > level up > speed up
        if (hasGameEnded)
        {
            
            yield return new WaitForSeconds(timeBetweenMicrogames / 2f);
            Time.timeScale = 1; //reset speed
            if (isEndless) hasWonLastMicrogame = true; //to reset music to normal
                                //PostGameScreenCoverWithUI.SetActive(true);
            screenCoverUIAnim.SetBool("globalVictory", overallGameVictoryState);
            endScoreText.text = "Score: " + score;
            screenCoverUIAnim.SetTrigger("gameEnd");
        }
        else if (!isTutorialMode)
        {
            {
                yield return new WaitForSeconds(timeBetweenMicrogames / 2f);
                if (!isEndless && score >= subwayLine.microgamesUntilFinal)
                {
                    trainDoorsAnim.SetBool("focusOnScreen",true);
                    scoreAndLivesText.text = "END OF THE LINE!";
                    
                    yield return new WaitForSeconds(timeBetweenMicrogames / 2f);
                    scoreAndLivesText.text = "♥x" + lives.ToString() + "  " + score.ToString();
                    trainDoorsAnim.SetBool("focusOnScreen",false);
                }
                //else if(we implement level ups) TODO
                else if (score % subwayLine.SpeedUpEveryNMicrogames * (score >= 90 ? 1 : 2) == 0 && Time.timeScale < maxTimescale) //borrowing back from mindwave, after score 90 speed ups become half as common, and there is a limit
                {
                    trainDoorsAnim.SetBool("focusOnScreen",true);
                    Debug.Log("SPEED UP!");
                    scoreAndLivesText.text = "SPEED UP!";
                    Time.timeScale += subwayLine.SpeedUpByHowMuch;
                    //TODO FMOD event trigger/value change
                    yield return new WaitForSeconds(timeBetweenMicrogames / 2f);
                    scoreAndLivesText.text = "♥x" + lives.ToString() + "  " + score.ToString();
                    trainDoorsAnim.SetBool("focusOnScreen",false);
                }

                prepForNextMicrogame();
            }
        }
        else
        {
            yield return new WaitForSeconds(timeBetweenMicrogames / 4f);
            //yield return new WaitForSecondsRealtime(1f);
            if (isTutorialMode) tutorialAnim.SetBool("isDuringGameplay", false);
            Debug.Log(dialogueSets.Length);
            Debug.Log(dialogueSets[score].dialogueTextChunks.Count);
            tutorialText.text = dialogueSets[score].dialogueTextChunks[0];
            int currentTextReading = 0;
            while (currentTextReading < dialogueSets[score].dialogueTextChunks.Count)
            {
                tutorialText.text = dialogueSets[score].dialogueTextChunks[currentTextReading];
                if (Input.touchCount > 0)
                {
                    Touch theTouch = Input.GetTouch(0);
                    if (theTouch.phase == TouchPhase.Ended)
                    {
                        currentTextReading++;
                        /*
                        if (dialogueSets[score].dialogueTextChunks[currentTextReading].StartsWith("<showIcon>"))
                        {
                            inputTypeSpriteRenderer.sprite = inputTypeIcons.
                        }*/
                    }
                }
                yield return new WaitForEndOfFrame();
            }
            if (isTutorialMode) tutorialAnim.SetBool("isDuringGameplay", true);
            prepForNextMicrogame();
            //Debug.LogError("Ezra needs to implement the  dialogue system");
        }
    }
    

    public void createNewMicrogame(GameObject microgamePrefab) //NOTE that this DOES NOT choose the microgame. you have to pass the microgame in externally. will probably write something for this later
    {

        if (SingleMicrogameManager.MicrogameSingleton)
        {
            Debug.LogError("ERROR: tried to make a new microgame while one already exists!");
            return;
        }
        GameObject microgameObject = Instantiate(microgamePrefab, this.transform);
        SingleMicrogameManager microgameScript = microgameObject.GetComponent<SingleMicrogameManager>();
        SingleMicrogameManager.MicrogameSingleton = microgameScript;
        microgameScript.setupMicrogame();
        //wait for doors open here
    }
    public void prepForNextMicrogame()
    {
        //
        StartCoroutine(PrepForNextMicrogameCoroutine());
        //swaws//
    }
    IEnumerator PrepForNextMicrogameCoroutine() //call this after the speed up and whatever before doors open
    {
        Debug.Log("preparing next game");
        GameObject nextMicrogamePrefab = pickNextMicrogame();
        Debug.Log("next game is " + nextMicrogamePrefab.name);
        SingleMicrogameManager nextMicrogameManager = nextMicrogamePrefab.GetComponent<SingleMicrogameManager>();

        //!!!!!
        //if(not final game){
        createNewMicrogame(nextMicrogamePrefab);

        inputTypeImageElement.sprite = getIconForInputType(nextMicrogameManager.inputType);
        yield return new WaitForSeconds(0.1f);
        inputTypeImageElement.enabled = (true);
        //anim trigger for input type icon
        //yield return new WaitForSeconds(timeBetweenMicrogames / 4);
        trainDoorsAnim.ResetTrigger("CloseDoors");
        gameVerbText.text = nextMicrogameManager.gameStartWord;
        
        //anim text onto screen
        yield return new WaitForSeconds(timeBetweenMicrogames / 4f);
        //doors open anim trigger
        gameVerbText.enabled = true;
        yield return new WaitForSeconds(timeBetweenMicrogames / 8f);
        trainDoorsAnim.SetTrigger("OpenDoors");
        RuntimeManager.PlayOneShot(trainOpen, transform.position);// open sound here
        if (isTutorialMode) tutorialAnim.SetBool("isDuringGameplay", true);
        
        scoreAndLivesText.enabled = false;
        SingleMicrogameManager.MicrogameSingleton.startMicrogame(); //I always feel like singletons are race conditions waiting to happen despite the fact that they prevent that very thing from happening
        
        //get the input type sprite outta da way
        inputTypeImageElement.enabled = (false);
        yield return new WaitForSeconds(1f);
        //text deletes later
        gameVerbText.enabled = false;
        

    }
    public GameObject pickNextMicrogame()
    {
        if (!isEndless && score >= subwayLine.microgamesUntilFinal)
        {
            return subwayLine.finalMicrogamePrefab;
        }
        else //if (subwayLine.gameAndPosterOrderMatters)
        {
            if (score % microgamesList.Count == 0 && score > 0 && !subwayLine.gameAndPosterOrderMatters)
            {
                microgamesList = microgamesList.OrderBy(x => Random.value).ToList(); //reshuffle
            }
            return microgamesList[score % microgamesList.Count]; //list was randomized in start already 
            //    //    //
        }
        /*else
        {
            //random microgame
            return microgamesList[Random.Range(0, microgamesList.Count)];
        }*/
    }
}
