using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMove : State
{
    [SerializeField]
    protected float _speedWalkIn = 10;

    [SerializeField]
    protected string nameV = "Vertical";

    public override void Do()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            GetComponentInParent<FSMController>().SwitchState(FSMController.CharacterState.Move);
        }

        float move = Input.GetAxis(nameV) * _speedWalkIn * Time.deltaTime;

        if (move == 0)
            GetComponentInParent<FSMController>().SwitchState(FSMController.CharacterState.Idle);

        transform.parent.parent.Translate(0, 0, move);
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Move Enter");
    }
}
