using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerDieState : State<PlayerController>
{
    public override void Enter()
    {
        base.Enter();
        Owner.Anim.CrossFadeInFixedTime("Die",0.1f);
        Owner.GetFeature<PlayerMovement>()?.SetMovement(Vector2.zero, 0f);
        Owner.PlayerInputHandler.enabled = false;
        
        Owner.StartCoroutine(ShowGameOver());

    }
    private IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(1.250f);

    }

}

