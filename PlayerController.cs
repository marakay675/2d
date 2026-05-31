using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 6;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;

    private void Update()
    {
        ProcessInput();
    }

    private void ProcessInput()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
            bool hasJumpped;

        Vector2 direction = new Vector2(moveX, moveY);

        transform.Translate(direction * _speed * Time.deltaTime, Space.World);

        if (moveX > 0)
        {
            _spriteRenderer.flipX = false;
        }
        else if (moveX < 0)
        {
            _spriteRenderer.flipX = true;
        }

        if (moveY > 0)
            hasJumpped = true;
        else
            hasJumpped = false;

            _animator.SetBool("HasJumpped", hasJumpped);

            bool isRunning = moveX != 0;

        _animator.SetBool("IsRunning", isRunning);
    }
}

