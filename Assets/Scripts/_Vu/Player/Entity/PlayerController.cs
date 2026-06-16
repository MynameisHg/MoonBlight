using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(PlayerInputHandler))]

public class PlayerController : Entity<PlayerController>
{
    public Rigidbody2D Rb { get; private set; }
    public Animator Anim { get; private set; }
    public SpriteRenderer Sprite {  get; private set; }
    public PlayerInputHandler PlayerInputHandler { get; private set; }
    public PlayerStats PlayerStats { get; private set; }


    public bool IsFacingRight = false;
    protected override void RegisterStates()
    {
        StateMachine.RegisterState(new PlayerIdleState());
        StateMachine.RegisterState(new PlayerRunState());
        StateMachine.RegisterState(new PlayerHurtState());
        StateMachine.RegisterState(new PlayerDieState());
    }

    protected override void OnStart()
    {
        StateMachine.Initialize<PlayerIdleState>();

    }

    protected override void OnAwake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Anim = GetComponentInChildren<Animator>();
        Sprite = GetComponentInChildren<SpriteRenderer>();
        PlayerInputHandler = GetComponent<PlayerInputHandler>();
        PlayerStats = GetComponent<PlayerStats>();
    }
    protected override void OnUpdate()
    {
        //CheckIfShouldFlip();
    }
}

