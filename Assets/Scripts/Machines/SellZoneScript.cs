using UnityEngine;
using UnityEngine.UIElements;

public class SellZoneScript : MonoBehaviour
{
    private PlayerWallet wallet;

    private void Start()
    {
        wallet = FindAnyObjectByType<PlayerWallet>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Cube")) return;

        if (other.TryGetComponent(out CubeValue cube))
        {
            wallet.AddMoney(cube.Value * (wallet.rebirthLevel + 1) * wallet.moneyBoostMult);
        }

        Destroy(other.gameObject);
    }
}