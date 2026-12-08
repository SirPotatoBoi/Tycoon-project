using Unity.VisualScripting;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public long money { get; private set; }
    public int rebirthLevel { get; private set; }
    public bool hasInfMoney = false;

    public int buttonsBought { get; private set; }

    private void Update()
    {
        if (hasInfMoney)
        {
            money = 999999;
        }
    }

    public void ButtonBought()
    { buttonsBought++; }

    public void ResetButtons()
    {  buttonsBought = 0; }

    public void AddMoney(int amount)
    { money += amount; }

    public void RemoveMoney(int amount)
    { money -= amount; }

    public void SetMoney(int amount)
    { money  = amount; }

    public void addRebirth()
    {  rebirthLevel++; }
}
