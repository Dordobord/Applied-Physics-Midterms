using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField]private float mouseSensi = 100f;
    [SerializeField]private Transform player;
    float horizontalRot = 0f;

    private void Start() 
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensi * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensi * Time.deltaTime;

        horizontalRot -= mouseY;
        horizontalRot = Mathf.Clamp(horizontalRot, -90f, 90f);

        transform.localRotation = Quaternion.Euler(horizontalRot, 0, 0);

        player.Rotate(Vector3.up * mouseX);
    }
}
