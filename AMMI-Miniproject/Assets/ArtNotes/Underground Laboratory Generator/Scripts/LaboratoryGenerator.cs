
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ArtNotes.UndergroundLaboratoryGenerator
{
    public class LaboratoryGenerator : MonoBehaviour
    {
        [Header("Player Things")]
        public GameObject Player;

        [Header("Generation Settings")]
        public bool GenerateOnStart = true;
        public int HandleCount = 6;

        [Range(3, 100)]
        public int RoomCount = 9;

        [Header("Room Prefabs")]
        public Cell[] CellPrefabs;

        [Header("Door Prefabs")]
        public GameObject[] DoorPrefabs;
        public GameObject InsteadDoor;
        public GameObject InsteadDoorHandle;
        public GameObject InsteadDoorExit;
        private Transform[] leverLocations;
        public HeartRate heartRateScript;

        [Header("Placement Settings")]
        [Range(1, 500)]
        public int MaxPlacementAttempts = 100;

        [Range(1, 5000)]
        public int MaxGenerationAttempts = 1000;


        private readonly List<Transform> AvailableExits =
            new List<Transform>();

        private readonly List<BoxCollider> PlacedRoomColliders =
            new List<BoxCollider>();


        private void Start()
        {
            if (GenerateOnStart)
            {
                leverLocations = new Transform[HandleCount];
                StartCoroutine(GenerateLaboratory());
                Player.transform.position = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
            }
        }


        private IEnumerator GenerateLaboratory()
        {
            // Validate settings

            if (CellPrefabs == null || CellPrefabs.Length == 0)
            {
                Debug.LogError("No Cell Prefabs assigned!");
                yield break;
            }

            if (DoorPrefabs == null || DoorPrefabs.Length == 0)
            {
                Debug.LogError("No Door Prefabs assigned!");
                yield break;
            }

            if (InsteadDoor == null)
            {
                Debug.LogError("InsteadDoor prefab is missing!");
                yield break;
            }


            AvailableExits.Clear();
            PlacedRoomColliders.Clear();


            // ------------------------------------------------
            // CREATE STARTING ROOM
            // ------------------------------------------------

            Cell startRoom = Instantiate(
                CellPrefabs[Random.Range(0, CellPrefabs.Length)],
                transform.position,
                transform.rotation,
                transform
            );

            if (startRoom == null || startRoom.TriggerBox == null)
            {
                Debug.LogError("Starting room has no TriggerBox!");
                yield break;
            }

            startRoom.TriggerBox.enabled = true;

            PlacedRoomColliders.Add(startRoom.TriggerBox);

            AddRoomExits(startRoom);


            int roomsLeft = RoomCount - 1;
            int generationAttempts = 0;


            // ------------------------------------------------
            // GENERATE ROOMS
            // ------------------------------------------------

            while (roomsLeft > 0 &&
                   generationAttempts < MaxGenerationAttempts)
            {
                generationAttempts++;

                // Remove destroyed exits
                AvailableExits.RemoveAll(exit => exit == null);

                if (AvailableExits.Count == 0)
                {
                    Debug.LogWarning(
                        "No available exits left. Generation stopped."
                    );
                    break;
                }


                // Create a random room

                Cell newRoom = Instantiate(
                    CellPrefabs[Random.Range(0, CellPrefabs.Length)],
                    transform.position,
                    transform.rotation,
                    transform
                );

                if (newRoom == null ||
                    newRoom.TriggerBox == null ||
                    newRoom.Exits == null ||
                    newRoom.Exits.Length == 0)
                {
                    Debug.LogError(
                        "A room prefab is missing TriggerBox or Exits!"
                    );

                    if (newRoom != null)
                        Destroy(newRoom.gameObject);

                    yield return null;
                    continue;
                }


                newRoom.TriggerBox.enabled = true;


                // Save original rotation
                Quaternion originalRotation =
                    newRoom.transform.rotation;


                bool roomPlaced = false;

                Transform selectedExit = null;
                Transform createdExit = null;


                // ------------------------------------------------
                // TRY PLACING THE ROOM
                // ------------------------------------------------

                for (int attempt = 0;
                     attempt < MaxPlacementAttempts;
                     attempt++)
                {
                    AvailableExits.RemoveAll(exit => exit == null);

                    if (AvailableExits.Count == 0)
                        break;


                    // Reset room rotation and position

                    newRoom.transform.rotation = originalRotation;
                    newRoom.transform.position = transform.position;


                    // Choose random exits

                    createdExit = AvailableExits[
                        Random.Range(0, AvailableExits.Count)
                    ];

                    GameObject selectedExitObject =
                        newRoom.Exits[
                            Random.Range(0, newRoom.Exits.Length)
                        ];

                    if (selectedExitObject == null)
                        continue;

                    selectedExit = selectedExitObject.transform;


                    // --------------------------------------------
                    // ROTATE ROOM
                    // --------------------------------------------

                    float angleDifference =
                        createdExit.eulerAngles.y + 180f -
                        selectedExit.eulerAngles.y;

                    newRoom.transform.rotation =
                        Quaternion.AngleAxis(
                            angleDifference,
                            Vector3.up
                        ) * newRoom.transform.rotation;


                    // --------------------------------------------
                    // POSITION ROOM
                    // --------------------------------------------

                    Vector3 positionDifference =
                        createdExit.position - selectedExit.position;

                    newRoom.transform.position += positionDifference;


                    // Update physics transforms

                    Physics.SyncTransforms();


                    // --------------------------------------------
                    // CHECK ROOM COLLISIONS
                    // --------------------------------------------

                    bool collided = CheckRoomCollision(
                        newRoom.TriggerBox
                    );


                    if (!collided)
                    {
                        roomPlaced = true;
                        break;
                    }


                    yield return null;
                }


                // ------------------------------------------------
                // ROOM SUCCESSFULLY PLACED
                // ------------------------------------------------

                if (roomPlaced &&
                    createdExit != null &&
                    selectedExit != null)
                {
                    roomsLeft--;

                    // Register the new room's collider

                    PlacedRoomColliders.Add(
                        newRoom.TriggerBox
                    );


                    // Add all new exits except the connected one

                    for (int i = 0; i < newRoom.Exits.Length; i++)
                    {
                        if (newRoom.Exits[i] == null)
                            continue;

                        Transform exit =
                            newRoom.Exits[i].transform;

                        if (exit != selectedExit)
                        {
                            AvailableExits.Add(exit);
                        }
                    }


                    // Remove the connected old exit

                    AvailableExits.Remove(createdExit);


                    // --------------------------------------------
                    // CREATE CONNECTING DOOR
                    // --------------------------------------------

                    Instantiate(
                        DoorPrefabs[
                            Random.Range(0, DoorPrefabs.Length)
                        ],
                        createdExit.position,
                        createdExit.rotation,
                        transform
                    );


                    // Remove connected exits

                    Destroy(createdExit.gameObject);
                    Destroy(selectedExit.gameObject);


                    Debug.Log(
                        "Room placed! Remaining rooms: " + roomsLeft
                    );
                }
                else
                {
                    // Room could not be placed

                    Destroy(newRoom.gameObject);

                    Debug.Log(
                        "Could not find a valid position for a room."
                    );
                }


                Physics.SyncTransforms();

                yield return null;
            }


            // ------------------------------------------------
            // CREATE INSTEAD DOORS
            // ------------------------------------------------

            AvailableExits.RemoveAll(exit => exit == null);

            for(int i = 0; i < AvailableExits.Count; i++)
            {
                if (AvailableExits[i] == null)
                    continue;
                if(i == 0)
                {
                    InsteadDoorExit.transform.position = AvailableExits[i].position;
                    InsteadDoorExit.transform.rotation = AvailableExits[i].rotation;
                }
                else if((AvailableExits.Count - i == HandleCount) || (Random.Range(0, 2) < 1 && HandleCount > 0))
                {
                    GameObject lever = Instantiate(
                        InsteadDoorHandle,
                        AvailableExits[i].position,
                        AvailableExits[i].rotation,
                        transform
                    );
                    HandleCount--;
                    leverLocations[HandleCount] = lever.transform;
                }
                else
                {
                    Instantiate(
                        InsteadDoor,
                        AvailableExits[i].position,
                        AvailableExits[i].rotation,
                        transform
                    );
                }

                Destroy(AvailableExits[i].gameObject);
            }


            Physics.SyncTransforms();


            // ------------------------------------------------
            // FINISHED
            // ------------------------------------------------

            if (roomsLeft > 0)
            {
                Debug.LogWarning(
                    "Generation finished with " +
                    roomsLeft + " rooms missing."
                );
            }
            else
            {
                Debug.Log(
                    "Laboratory successfully generated! Rooms: " +
                    RoomCount
                );
            }

            heartRateScript.FindLevers(leverLocations);
        }


        // ====================================================
        // COLLISION DETECTION
        // ====================================================

        private bool CheckRoomCollision(BoxCollider candidate)
        {
            if (candidate == null)
                return true;

            Physics.SyncTransforms();


            // Compare the candidate room against every
            // previously placed room.

            for (int i = 0; i < PlacedRoomColliders.Count; i++)
            {
                BoxCollider existing = PlacedRoomColliders[i];

                if (existing == null || !existing.enabled)
                    continue;


                Vector3 direction;
                float distance;


                bool overlapping = Physics.ComputePenetration(
                    candidate,
                    candidate.transform.position,
                    candidate.transform.rotation,

                    existing,
                    existing.transform.position,
                    existing.transform.rotation,

                    out direction,
                    out distance
                );


                if (overlapping)
                {
                    return true;
                }
            }

            return false;
        }


        // ====================================================
        // ADD ROOM EXITS
        // ====================================================

        private void AddRoomExits(Cell room)
        {
            if (room.Exits == null)
                return;

            foreach (GameObject exit in room.Exits)
            {
                if (exit != null)
                {
                    AvailableExits.Add(exit.transform);
                }
            }
        }
    }
}
