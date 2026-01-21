using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputField : MonoBehaviour
{
    private string input;

    public string inputtedName { get { return input; } }

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void ReadStringInput(string name)

    {
        input = name;
        Debug.Log(input);
    }
}
