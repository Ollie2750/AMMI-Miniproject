using ArtNotes.UndergroundLaboratoryGenerator;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class ExitDoorCheck : MonoBehaviour
{
    public static ExitDoorCheck instance;
    public List<GameObject> leverList = new List<GameObject>();
    [SerializeField] private GameObject[] lightsArray;

    [SerializeField] private Material redMat;
    [SerializeField] private Material greenMat;

    [SerializeField] private Transform WinLocation;
    [SerializeField] private TMP_Text WinTimeLeft;
    [SerializeField] private HeartRate TimeManager;

    [SerializeField] private GameObject player;

    private void Awake()
    {
        instance = this;
    }


    private void FixedUpdate()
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

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer != 6) return;

        for (int i = 0; i < leverList.Count; i++)
        {
            if (leverList[i].GetComponent<Lever>().pulled == false)
            {
                return;
            }
        }

        player.transform.position = WinLocation.position;
        WinTimeLeft.text = ((int)TimeManager.GetTimeLeft()).ToString();
    }
}
