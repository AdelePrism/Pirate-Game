using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class GenerateCrew : MonoBehaviour
{

    [SerializeField] private CrewMember crewPrefab;
    private string[][] names = new string[3][];
    public List<string> firstName;
    public List<string> lastName;
    public List<string> jobName;
    private MaterialPropertyBlock headProperty, bodyProperty;
    private string givenName;
    int num = 0;

    [InspectorButton("CreateCrewmember")]
    public bool NewCrew;

    // Start is called before the first frame update
    void Start()
    {
        names[0] = new string[4] { "Amelia ", "Freya ", "Ben ", "Noah " };
        names[1] = new string[4] { "Crystal ", "Ivy ", "Zephyr ", "Reef " };
        names[2] = new string[4] { "Farmer", "Blacksmith", "Mercenary", "Builder" };
        headProperty = new MaterialPropertyBlock();
        bodyProperty = new MaterialPropertyBlock();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {
            CreateCrewmember();
        }
    }

    public void CreateCrewmember() {
        headProperty = new MaterialPropertyBlock();
        bodyProperty = new MaterialPropertyBlock();

        //num++;
        SetNames();
        //givenName = num.ToString();
        SetColors();
        CrewMember newCrew = Instantiate(crewPrefab);
        newCrew.name = givenName;
        newCrew.GetComponentsInChildren<MeshRenderer>()[0].SetPropertyBlock(headProperty);
        newCrew.GetComponentsInChildren<MeshRenderer>()[1].SetPropertyBlock(bodyProperty);
        newCrew.Setup(givenName);
        //newCrew.target = GameObject.Find((num - 1).ToString()).transform;
    }

    void SetNames() {
            givenName = firstName[Random.Range(0, firstName.Count)] + " " + 
                        lastName[Random.Range(0, lastName.Count)] + " the " + 
                        jobName[Random.Range(0, jobName.Count)];
    }

    void SetColors() {
        float headColor = Random.value * 0.7f + 0.3f; //A number between 0.3 and 1
        //float random = (Random.value);
        //float headColor = random; //A number between 0.3 and 1
        headProperty.SetColor("_BaseColor", new Color(headColor, 0.745f * headColor, 0.588f * headColor, 255));
        bodyProperty.SetColor("_BaseColor", Color.HSVToRGB(Random.value, 0.82f, 1));
    }
}
