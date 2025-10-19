using UnityEngine;

public class WheelController : MonoBehaviour
{
    public Transform wheel;
    public float spinSpeed = 500f;
    public float deceleration = 100f;

    private float currentSpeed = 0f;
    private bool isSpinning = false;

    private int segmentCount = 5; // 改成 5 個區塊

    void Update()
    {
        if ((Input.GetMouseButtonDown(0) || Input.touchCount > 0) && !isSpinning)
        {
            StartSpin();
        }

        if (isSpinning)
        {
            wheel.Rotate(0, 0, currentSpeed * Time.deltaTime);
            currentSpeed -= deceleration * Time.deltaTime;

            if (currentSpeed <= 0)
            {
                currentSpeed = 0;
                isSpinning = false;
                OnSpinEnd();
            }
        }
    }

    void StartSpin()
    {
        currentSpeed = spinSpeed;
        isSpinning = true;
    }

    void OnSpinEnd()
    {
        float zRotation = wheel.eulerAngles.z % 360f;
        float anglePerSegment = 360f / segmentCount;
        int sector = Mathf.FloorToInt(zRotation / anglePerSegment);
        Debug.Log("轉盤停止角度：" + zRotation + "，中獎區塊：" + sector);
    }
}