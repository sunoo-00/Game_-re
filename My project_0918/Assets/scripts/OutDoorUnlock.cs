using UnityEngine;

public class OutDoorUnlock : MonoBehaviour
{
    private void Start()
    {
        bool insideComplete =
            PlayerPrefs.GetInt("Inside_Scene_Complete", 0) == 1;

        bool outsideComplete =
            PlayerPrefs.GetInt("outside_Scene_Complete", 0) == 1;

        // 두 공간 모두 완료했을 때만 문 활성화
        gameObject.SetActive(insideComplete && outsideComplete);
    }
}
