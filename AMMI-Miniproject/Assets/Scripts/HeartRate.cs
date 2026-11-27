using extOSC;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class HeartRate : MonoBehaviour
{
    public OSCReceiver receiver;
    public DynamicMoveProvider moveProvider;

    [Header("Heart Rate")]
    public float heartRate = 60;

    [Header("Sonar")]
    [SerializeField] private GameObject playerCamera;
    [SerializeField] private GameObject sonarParent;
    private Transform[] leverLocations;
    [SerializeField] private GameObject sonar;
    [SerializeField] private GameObject[] sonarDots;
    [SerializeField] private float sonarCooldown;
    private float sonarTimer;
    [SerializeField] private float sonarGrowSpeed;
    [SerializeField] private GameObject sonarEdge;
    private float distanceScale;


    private void Start()
    {
        receiver.Bind("/avatar/parameters/HR", OnHeartRateReceived);
        sonar.GetComponent<Image>().enabled = false;
        distanceScale = sonarEdge.transform.localPosition.x - sonar.transform.localPosition.x;
    }

    public void FindLevers(Transform[] leverWalls)
    {
        leverLocations = leverWalls;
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

    private void FixedUpdate()
    {
        if (leverLocations == null) return;

        sonarTimer += Time.deltaTime;
        sonarParent.transform.localEulerAngles = new Vector3(0, 0, playerCamera.transform.eulerAngles.y);


        if (sonarTimer > sonarCooldown)
        {
            sonarTimer = 0;
            sonar.GetComponent<Image>().enabled = true;
            sonar.transform.localScale = Vector3.zero;
        }
        if(sonar.GetComponent<Image>().enabled)
        {
            float speed = sonarGrowSpeed * Time.deltaTime;
            sonar.transform.localScale += new Vector3(speed, speed, 0);
            if(sonar.transform.localScale.x > 3)
            {
                sonar.GetComponent<Image>().enabled = false;
            }

            for(int i = 0; i < leverLocations.Length; i++)
            {
                Vector3 distance = (leverLocations[i].position - sonar.transform.position) * distanceScale;
                sonarDots[i].transform.localPosition = new Vector3(distance.x * distanceScale, distance.z * distanceScale, -.004f);
                if ((sonarDots[i].transform.localPosition - sonar.transform.localPosition).magnitude <= (sonar.transform.localScale.x * distanceScale)/3)
                {
                    sonarDots[i].SetActive(true);
                }
                else { sonarDots[i].SetActive(false); }

                //Debug.Log("Dot distance from sonar middel: " + (sonarDots[i].transform.localPosition - sonar.transform.localPosition).magnitude.ToString() + "|| And current Sonar scan distance: " + ((sonar.transform.localScale.x * distanceScale)/3).ToString());
                
            }
        }
    }
}
