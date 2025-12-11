using UnityEngine;

public class ChoseUrChar : MonoBehaviour
{
    [SerializeField] private bool enableRotation = true; // Bật/tắt rotation
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0, 100, 0); // Tốc độ xoay
        void Update()
    {
        if (enableRotation)
        {
            // Xoay object theo rotationSpeed
            transform.Rotate(rotationSpeed * Time.deltaTime);
        }
    }
}
