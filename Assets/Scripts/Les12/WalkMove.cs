using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkMove : BaseMove
{
    public WalkMove(float speed, Transform moveTransform, Animator anim, string nameClip) : base(speed, moveTransform, anim, nameClip)
    {
    }
}
