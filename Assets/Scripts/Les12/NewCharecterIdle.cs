using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewCharecterIdle : CharacterIdle
{
    public override void Do()
    {
        float move = Input.GetAxis(nameV) * Time.deltaTime;
        if (move != 0)
            GetComponentInParent<FSMControllerLes12>().SwitchState(FSMControllerLes12.NewCharacterState.Move);
    }
}
