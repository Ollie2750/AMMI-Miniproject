using extOSC;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class HeartRate : MonoBehaviour
{
    public OSCReceiver receiver;
    public DynamicMoveProvider moveProvider;

    [Header("Heart Rate")]
    public float heartRate;

    private void Start()
    {
        receiver.Bind("/avatar/parameters/HR", OnHeartRateReceived);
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

        moveProvider.moveSpeed = heartRate/10;
    }
}
