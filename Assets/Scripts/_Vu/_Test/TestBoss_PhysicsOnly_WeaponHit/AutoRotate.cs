using UnityEngine;

/// <summary>
/// Gắn lên weapon nếu muốn weapon quay để test va chạm.
/// Chỉ xoay transform, không set velocity của Boss.
/// </summary>
public class AutoRotate : MonoBehaviour
{
    public float rotateSpeed = 100f;

    private void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}
