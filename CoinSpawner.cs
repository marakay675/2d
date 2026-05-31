using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private Object _prefab;

    private bool _hasSpawned;

    private void Start()
    {
        _hasSpawned = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (_hasSpawned == false)
            {
                _hasSpawned = true;
                Spawn();
            }
        }
    }

    private void Spawn()
    {
        Vector3 spawnOffset = new Vector3(0, 2, 0);
        Vector3 spawnPosition = transform.position + spawnOffset;

        Instantiate(_prefab, spawnPosition, Quaternion.identity);
    }
}
