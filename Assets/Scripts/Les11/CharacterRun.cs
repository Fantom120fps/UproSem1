using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterRun : State
{
    [SerializeField]
    private float _speedWalkIn = 28;

    [SerializeField]
    private string nameV = "Vertical";

    public override void Do()
    {
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            GetComponentInParent<FSMController>().SwitchState(FSMController.CharacterState.Move);
        }

        float move = Input.GetAxis(nameV) * _speedWalkIn * Time.deltaTime;

        transform.parent.parent.Translate(0, 0, move);
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Run Enter");
    }
}
