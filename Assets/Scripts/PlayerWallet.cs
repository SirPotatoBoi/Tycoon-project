using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public int money { get; private set; }

    public void AddMoney(int amount)
    { money += amount; }

    public void RemoveMoney(int amount)
    { money -= amount; }
}
