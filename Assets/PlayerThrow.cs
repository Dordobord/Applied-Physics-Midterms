using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerThrow : MonoBehaviour
{
    [SerializeField]private GameObject grenadePrefab;
    [SerializeField]private Transform firePoint;
    [SerializeField]private float force = 15f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            Throw();
        }
    }

    private void Throw()
    {
        GameObject nade = Instantiate(grenadePrefab, firePoint.position, Quaternion.identity);

        Rigidbody rb = nade.GetComponent<Rigidbody>();
        rb.AddForce(firePoint.forward * force, ForceMode.VelocityChange);
    }
}
