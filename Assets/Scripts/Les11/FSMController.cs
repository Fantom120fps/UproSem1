using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FSMController : MonoBehaviour
{
    [SerializeField]
    private Stste _idle;
    [SerializeField]
    private Stste _move;
    [SerializeField]
    private Stste _run;

    ILeveStateMachine _levelStateMachine = new ILeveStateMachine();

    public void Init()
    {
        _levelStateMachine.AddState(_idle);
        _levelStateMachine.AddState(_move);
        _levelStateMachine.AddState(_run);

        _levelStateMachine.SetState(_idle);
    }

    private void Update()
    {
        _levelStateMachine.Update();
    }
    private void FixedUpdate()
    {
        _levelStateMachine.Fixed();
    }

    public enum CharacterState
    {
        Idle,
        Move,
        Run
    }

    public void SwitchState(CharacterState state)
    {
        switch (state)
        {
            case CharacterState.Idle:
                _levelStateMachine.SetState(_idle);
                break;
            case CharacterState.Move:
                _levelStateMachine.SetState(_move);
                break;
            case CharacterState.Run:
                _levelStateMachine.SetState(_run);
                break;
        }
    }
}
