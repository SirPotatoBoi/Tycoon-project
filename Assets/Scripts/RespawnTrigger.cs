using UnityEngine;

public class RespawnTrigger : MonoBehaviour
{
    public Vector3 respawnPoint = new Vector3(0f, 20f, 0f);

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            other.transform.parent.position = respawnPoint;
        else
            Destroy(other.gameObject);
    }
}
