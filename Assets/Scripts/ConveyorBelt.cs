using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public Vector3 localDirection = Vector3.forward;
    public float speed = 3.0f;
    public float exitSpeed = 3.0f;

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            Vector3 worldDir = transform.TransformDirection(localDirection).normalized;
            rb.MovePosition(rb.position + worldDir * speed * Time.fixedDeltaTime);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            Vector3 dir = transform.TransformDirection(localDirection).normalized;
            Vector3 launch = dir * exitSpeed + Vector3.up * 0;
            rb.AddForce(launch, ForceMode.Impulse);
        }
    }
}