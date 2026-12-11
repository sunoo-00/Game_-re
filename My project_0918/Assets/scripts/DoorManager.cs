using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public GameObject door;

    private void Start()
    {
        bool unlocked =
            PlayerPrefs.GetInt("DoorUnlocked", 0) == 1;

        door.SetActive(unlocked);
    }
}