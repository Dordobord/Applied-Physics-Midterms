using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField]private float distance = 100f;
    [SerializeField]private LayerMask enemyMask;
    [SerializeField] private Camera cam;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, distance, enemyMask, QueryTriggerInteraction.Ignore))
            {
                Animator anim = hit.collider.GetComponent<Animator>();
                anim.enabled = false;
            }
        }
    }
}
