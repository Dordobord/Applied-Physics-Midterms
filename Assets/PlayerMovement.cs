using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]private float moveSpeed = 5f;
    private Rigidbody _rb;

    private void Awake() 
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        MovePlayer();   
    }

    private void MovePlayer()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector3 moveDirection = new Vector3(x, 0, y);

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
    }
}
