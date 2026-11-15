using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ILeveStateMachine : MonoBehaviour
{
    private Dictionary<Type, ILeveState> _levelState = new Dictionary<Type, ILeveState>();
    private ILeveState _currentState;
    private ILeveState CurrentState { get => _currentState;  }

    public  void  AddState(ILeveState state)
    {
        Type type = state.GetType();
        if (!_levelState.ContainsKey(type))
        {
            _levelState.Add(type, state);
        }
    }
    
    public void SetState(ILeveState state)
    {
        Type type = state.GetType();
        if(_currentState != null && _currentState.GetType() == type)
        {
            return;
        }
        if(_levelState.TryGetValue(type,out ILeveState newState))
        {
            _currentState?.Exit();
            _currentState = newState;
            _currentState.Enter();
        }
    }

    public void Fixed()
    {
        _currentState.FixedDo();
    }

    public void Update()
    {
        _currentState.Do();
    }
}
