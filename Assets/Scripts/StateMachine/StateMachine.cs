using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public EntityState currentState {  get; private set; }
    public bool canChangeState = true;

    public void Initalize(EntityState state)
    {
        canChangeState = true;
        currentState = state;
        currentState.Enter();
    }
    public void ChangeState(EntityState state)
    {
        if (canChangeState == false)
            return;

        currentState.Exit();
        currentState = state;
        currentState.Enter();
    }
    public void UpdateActiveState()
    {
        currentState.Update();
    }

    public void SwitchOffStateMachine() => canChangeState = false;
}
