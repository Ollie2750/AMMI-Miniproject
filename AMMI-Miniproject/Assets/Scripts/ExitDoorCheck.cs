using ArtNotes.UndergroundLaboratoryGenerator;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class ExitDoorCheck : MonoBehaviour
{
    public static ExitDoorCheck instance;
    public List<GameObject> leverList = new List<GameObject>();
    [SerializeField] private GameObject[] lightsArray;

    [SerializeField] private Material redMat;
    [SerializeField] private Material greenMat;

    private void Awake()
    {
        instance = this;
    }


    private void Update()
    {
        if (leverList.Count != 6) return;


        for (int i = 0; i < leverList.Count; i++)
        {
            if (leverList[i].GetComponent<Lever>().pulled == true)
            {
                lightsArray[i].gameObject.GetComponent<MeshRenderer>().material = greenMat;
            }
        }
        
    }
}
