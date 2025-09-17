using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SubwayLine", menuName = "Scriptable Objects/SubwayLine")]
public class SubwayLine : ScriptableObject
{
    public string lineName;
    [Range(-1, 100)] public int lineIndex; //-1 is TestLine
    public List<Sprite> posters;//, seatDwellers; //for the train between minigames
                                           //remember to have default fallbacks for each
    public List<GameObject> microgamePrefabs;
    public GameObject finalMicrogamePrefab;
    public bool gameAndPosterOrderMatters = false; //for tutorial, so that the train does everything in the right order

    public bool canPlayEndless = false; //just in case
    public int microgamesUntilFinal = 10;
    public float initialGameSpeed = 1f;
    public int SpeedUpEveryNMicrogames = 5;
    public int LevelUpEveryNMicrogames = 30;
    //if level up and speed up anims are ever to both play at the same time, only level up plays
    public float SpeedUpByHowMuch = 0.05f;
    


    // todo: subway line music, subway line minigame transition jingle for endless, get subway line scriptableobj of given microgamez
    // lines on menu/line select being associated with specific subway line scriptableobj
}
