using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private Transform[] _wayPoints;
    [SerializeField] private float _speed = 0.7f;

    private int _currentIndex = 0;
    private float _arrivalDistance = 0.5f;

    private void Update()
    {
        Vector2 direction = (_wayPoints[_currentIndex].position - transform.position).normalized;
        transform.Translate(direction * _speed * Time.deltaTime, Space.World);

        float distance = Vector2.Distance(transform.position, _wayPoints[_currentIndex].position);

        if (distance < _arrivalDistance)
        {
            _currentIndex++;

            if(GetComponent<SpriteRenderer>().flipX != true)
            GetComponent<SpriteRenderer>().flipX = true;
            else 
            GetComponent<SpriteRenderer>().flipX = false;

            if (_currentIndex == _wayPoints.Length)
                _currentIndex = 0;
        }
    }
}

