using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterIdle : Stste
{
    [SerializeField]
    private string nameV = "Vertical";

    public override void Do()
    {
        float move = Input.GetAxis(nameV) * Time.deltaTime;
        if (move != 0)
            GetComponentInParent<FSMController>().SwitchState(FSMController.CharacterState.Move);
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("Idel Enter");
    }
}
