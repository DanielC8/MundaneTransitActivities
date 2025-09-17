using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueSet", menuName = "Scriptable Objects/DialogueSet")]
public class DialogueSet : ScriptableObject
{
    [TextArea(1, 25)] public List<String> dialogueTextChunks;
}
