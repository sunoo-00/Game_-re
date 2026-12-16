
using UnityEngine;

public class GameReset : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetGameData()
    {
        PlayerPrefs.SetInt("Inside_Scene_Complete", 0);
        PlayerPrefs.SetInt("outside_Scene_Complete", 0);
        PlayerPrefs.SetInt("DoorUnlocked", 0);

        PlayerPrefs.Save();
    }
}
