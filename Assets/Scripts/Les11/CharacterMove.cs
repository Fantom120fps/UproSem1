using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterMove : Stste
{
    [SerializeField]
    private float _speedWalkIn = 10;

    [SerializeField]
    private string nameV = "Vertical";

    public override void Do()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            GetComponentInParent<FSMController>().SwitchState(FSMController.CharacterState.Run);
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
