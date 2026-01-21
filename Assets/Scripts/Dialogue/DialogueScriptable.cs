using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu]
public class DialogueScriptable : ScriptableObject
{
    public List<DialogueData> Descriptions;
}
[System.Serializable]
public struct DialogueData
{
    public string Dialogue;
}
