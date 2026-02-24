using System;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    [SerializeField]private float radius = 5f;
    [SerializeField]private LayerMask enemyMask;

    private bool exploded;

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded) return;
        exploded = true;

        TriggerGrenade();
        
    }

    private void TriggerGrenade()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, enemyMask);

         foreach (Collider hit in hits)
        {
            Animator anim = hit.GetComponentInParent<Animator>();   
            anim.enabled = false;
        }

        Destroy(gameObject);
    }
}
