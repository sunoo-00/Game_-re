
using UnityEngine;
using UnityEngine.InputSystem;

public class VisitZone : MonoBehaviour
{
    public VisitCounter counter;

    private bool visited = false;
    private bool isPlayerInside = false;

    private void Update()
    {
        if (isPlayerInside && !visited)
        {
            // New Input System 방식으로 E키 확인
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                Debug.Log("E키 입력 감지!");

                visited = true;

                if (counter != null)
                {
                    counter.Add();
                }
                else
                {
                    Debug.LogError("VisitCounter가 연결되지 않았습니다!");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            Debug.Log("Player가 Zone에 들어왔습니다!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            Debug.Log("Player가 Zone에서 나갔습니다!");
        }
    }
}
