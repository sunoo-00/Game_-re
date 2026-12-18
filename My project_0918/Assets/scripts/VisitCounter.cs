
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class VisitCounter : MonoBehaviour
{
    public int total = 2;
    public GameObject reward;

    private int seen = 0;
    private TMP_Text label;

    private void Start()
    {
        label = GetComponent<TMP_Text>();

        label.text = "관람 0 / " + total;

        reward.SetActive(false);
    }

    // VisitZone에서 E키를 눌렀을 때 호출
    public void Add()
    {
        if (seen >= total)
            return;

        seen++;

        label.text = "관람 " + seen + " / " + total;

        Debug.Log("현재 관람 횟수: " + seen);

        if (seen >= total)
        {
            reward.SetActive(true);
            label.text = "Complete!";

            CompleteScene();
        }
    }

    private void CompleteScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        PlayerPrefs.SetInt(sceneName + "_Complete", 1);
        PlayerPrefs.Save();

        CheckAllComplete();
    }

    private void CheckAllComplete()
    {
        bool inside_SceneComplete =
            PlayerPrefs.GetInt("Inside_Scene_Complete", 0) == 1;

        bool outside_SceneComplete =
            PlayerPrefs.GetInt("outside_Scene_Complete", 0) == 1;

        if (inside_SceneComplete && outside_SceneComplete)
        {
            PlayerPrefs.SetInt("DoorUnlocked", 1);
            PlayerPrefs.Save();
        }
    }
}
