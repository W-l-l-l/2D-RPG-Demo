using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy_MoveState : Enemy_GroundedState
{
    public Enemy_MoveState(Enemy enermy, StateMachine stateMachine, string animBoolName) : base(enermy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if(enemy.groundDectected == false || enemy.wallDetected)
        {
            enemy.Flip();
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        enemy.SetVelocity(enemy.moveSpeed * enemy.moveAnimSpeedMultiplier * enemy.facingDir, rb.velocity.y);

        if(enemy.groundDectected == false || enemy.wallDetected)
        {
            stateMachine.ChangeState(enemy.idleState);
            enemy.Flip();
        }
    }
}
