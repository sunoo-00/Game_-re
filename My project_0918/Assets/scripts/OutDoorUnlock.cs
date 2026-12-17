using UnityEngine;

public class OutDoorUnlock : MonoBehaviour
{
    public GameObject notice_board;

    private void Start()
    {
        bool insideComplete =
            PlayerPrefs.GetInt("Inside_Scene_Complete", 0) == 1;

        bool outsideComplete =
            PlayerPrefs.GetInt("outside_Scene_Complete", 0) == 1;

        // 두 공간 모두 완료했을 때만 문과 게시판 활성화
        bool isComplete = insideComplete && outsideComplete;

        gameObject.SetActive(isComplete);
        notice_board.SetActive(isComplete);
    }
}