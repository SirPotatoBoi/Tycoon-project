using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerWallet : MonoBehaviour
{
    public long money { get; private set; }
    public int rebirthLevel { get; private set; }
    public int buttonsBought { get; private set; }
    public int totalButtonsBought { get; private set; }

    public int moneyBoostMult { get; private set; } = 1;
    public float moneyBoostLength {  get; private set; }
    public float timer { get; private set; }

    public Key devKey = Key.Q;

    private long legitMoney;
    public bool hasInfMoney { get; private set; }

    public bool moneyBoostActive { get; private set; }

    private void Update()
    {
        if (Keyboard.current[devKey].wasPressedThisFrame)
            InfMoney(hasInfMoney);

        if (moneyBoostActive)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                moneyBoostActive = false;
                moneyBoostMult = 1;
            }
        }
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
    public void ApplyMoneyBoost(int multiplier, float length)
    {
        moneyBoostMult = multiplier;
        moneyBoostLength = length;
        timer = length;
        moneyBoostActive = true;
    }
}
