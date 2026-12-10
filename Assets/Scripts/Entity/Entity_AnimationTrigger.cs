using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity_AnimationTrigger : MonoBehaviour
{
    private Entity entity;
    private Entity_Combat entityCombot;

    protected virtual void Awake()
    {
        entity = GetComponentInParent<Entity>();
        entityCombot = GetComponentInParent<Entity_Combat>();
    }

    public void CurrentStateTrigger()
    {
        entity.CurrentStateAnimationTrigger();
    }

    private void AttackTrigger()
    {
        entityCombot.PerformAttack();
    }

}
