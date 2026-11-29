using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharecterAnim : MonoBehaviour
{
    [SerializeField] private Animator _animator;


    public void FindAnimator()
    {
        _animator = GetComponent<Animator>();
    }
    public void SetAvatar(Avatar avatar)
    {
        if (_animator == null)
        {
            Debug.Log("Animator not found");
            return;
        }
        _animator.avatar = avatar;
    }
    public void SetController(RuntimeAnimatorController controller)
    {
        if (_animator == null)
        {
            Debug.Log("Animator not found");
            return;
        }
        _animator.runtimeAnimatorController = controller;
    }

}
