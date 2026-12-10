using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Object_Chest : MonoBehaviour , IDamgable
{
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();
    private Animator anim => GetComponentInChildren<Animator>();
    private Entity_VFX fx => GetComponent<Entity_VFX>();

    [Header("Open Details")]
    [SerializeField] private Vector2 knockback;
    public bool TakeDamage(float damage,float elementalDamage,ElementType element, Transform damageDealer)
    {
        fx.PlayOnDamageVfx();

        anim.SetBool("ChestOpen", true);
        rb.velocity = knockback;

        rb.angularVelocity = Random.Range(-200f, 200f);

        return true;
    }

}
