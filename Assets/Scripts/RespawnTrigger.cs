using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class RespawnTrigger : MonoBehaviour
{
    public Vector3 respawnPoint { get; private set; } = new Vector3(15f, 0f, -15f);
    private GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            other.transform.parent.position = respawnPoint;
        else
            Destroy(other.gameObject);
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>().gameObject;
    }
}
