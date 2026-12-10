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

    private void Update()
    {
        if (Keyboard.current[devKey].wasPressedThisFrame)
            money = 9999999;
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

    public void AddToTotal()
    {  totalButtonsBought++; }
    public void ResetTotal()
    {  totalButtonsBought = 0; }
}
