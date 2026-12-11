using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWallet : MonoBehaviour
{
    public long money { get; private set; }
    public int rebirthLevel { get; private set; }
    public int buttonsBought { get; private set; }
    public int totalButtonsBought { get; private set; }

    public Key devKey = Key.Q;

    private long legitMoney;
    public bool hasInfMoney { get; private set; } = false;

    private void Update()
    {
        if (Keyboard.current[devKey].wasPressedThisFrame)
            InfMoney(hasInfMoney);
    }

    public void ButtonBought()
    { buttonsBought++; }
    public void ResetButtons()
    {  buttonsBought = 0; }

    public void AddMoney(long amount)
    { money += amount; }
    public void RemoveMoney(long amount)
    { money -= amount; }
    public void SetMoney(long amount)
    { money  = amount; }

    public void addRebirth()
    {  rebirthLevel++; }

    public void AddToTotal()
    {  totalButtonsBought++; }
    public void ResetTotal()
    {  totalButtonsBought = 0; }

    private void InfMoney(bool hasInfMoney)
    {
        if (!hasInfMoney)
        {
            legitMoney = money;
            this.hasInfMoney = true;
            SetMoney(999999999);
        }
        else
        {
            this.hasInfMoney = false;
            SetMoney(legitMoney);
        }
    }
}
