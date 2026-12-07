using UnityEngine;
using UnityEngine.UIElements;

public class SellZoneScript : MonoBehaviour
{
    public PlayerWallet wallet;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Cube")) return;

        if (other.TryGetComponent(out CubeValue cube))
        {
            wallet.AddMoney(cube.Value * (wallet.rebirthLevel + 1));
        }

        Destroy(other.gameObject);
    }
}