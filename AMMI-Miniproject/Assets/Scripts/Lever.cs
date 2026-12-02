
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Lever : MonoBehaviour
{
    public Transform leverHandle;
    public Transform handleMiddel;

    public float minAngle = 0f;
    public float maxAngle = 90f;
    public float handleSpeed;

    private XRGrabInteractable grabInteractable;
    private Transform hand;

    public bool pulled;


    private float currentAngle;

    void Awake()
    {
        grabInteractable =
            GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);

        ExitDoorCheck.instance.leverList.Add(gameObject);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject.transform;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        hand = null;
        gameObject.transform.position = handleMiddel.position;
        gameObject.transform.rotation = handleMiddel.rotation;

        Debug.Log(leverHandle.localEulerAngles.y);
    }

    void Update()
    {
        if (hand == null) return;

        Vector3 direction = hand.position - transform.position;

        float currentAngle = leverHandle.localEulerAngles.y;

        // Convert angle to -180 to 180 range
        if (currentAngle > 180)
            currentAngle -= 360;

        float targetAngle = currentAngle;

        if (hand.position.y > handleMiddel.position.y + .01f)
        {
            targetAngle = maxAngle;
        }
        else if (hand.position.y < handleMiddel.position.y - .01f)
        {
            targetAngle = minAngle;
        }

        float newAngle = Mathf.MoveTowards(
            currentAngle,
            targetAngle,
            handleSpeed * Time.deltaTime
        );

        leverHandle.localRotation = Quaternion.Euler(
            0,
            newAngle,
            0
        );

        if (currentAngle == -45)
        {
            Debug.Log("Lever Pulled");
            if (!pulled)
            {
                gameObject.GetComponent<AudioSource>().Play();
            }
            pulled = true;

        }
    }
}
