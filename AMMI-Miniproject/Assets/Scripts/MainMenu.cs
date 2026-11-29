using extOSC;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class MainMenu : MonoBehaviour
{
    public OSCReceiver receiver;

    [Header("Heart Rate")]
    public float heartRate = 60;
    [SerializeField] private TMP_Text watchHeartRate;

    [Header("Screen")]
    [SerializeField] private GameObject MoveScreen;
    [SerializeField] private GameObject RotateScreen;

    private void Start()
    {
        receiver.Bind("/avatar/parameters/HR", OnHeartRateReceived);
        MoveScreen.SetActive(true);
        RotateScreen.SetActive(false);
    }

    private void OnHeartRateReceived(OSCMessage message)
    {
        Debug.Log(message);
        if (message.ToFloat(out float bpm))
        {
            heartRate = bpm;
            Debug.Log("Heart Rate: " + heartRate + " BPM");
        }
        else if (message.ToInt(out int bpmInt))
        {
            heartRate = bpmInt;
            Debug.Log("Heart Rate: " + heartRate + " BPM");
        }

        watchHeartRate.text = heartRate.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            MoveScreen.SetActive(false);
            RotateScreen.SetActive(true);
        }
    }
}