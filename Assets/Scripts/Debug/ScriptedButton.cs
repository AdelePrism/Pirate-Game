using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptedButton : MonoBehaviour
{


    [InspectorButton("OnButtonClicked")]
    public bool zap;

    private void OnButtonClicked() {
        GetComponent<CrewMember>().ReduceHealth(5, GameObject.Find("Cube (1)"));
    }
}
