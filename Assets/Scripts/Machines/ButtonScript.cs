using System.Reflection.PortableExecutable;
using TMPro;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    [Header("Machine, level and base cost")]
    public GameObject machine;
    public int machineLevel;
    public int baseCost = 20;

    [Header("Refferences")]
    public DropperScript dropper; //leave one or the other null depending on what the button is assigned to
    public UpgraderScript upgrader = null;
    public PlayerWallet wallet = null;

    [Header("Next Phase")]
    public GameObject nextPhase;
    public PhaseButtonCounter phaseProgressTracker;

    [Header("Misc")]
    public Material[] materials; // index 0 = red/locked, index 1 = green/canBuy
    public bool isStarterButton = false;

    private bool canBuy = false;
    private bool bought = false;
    private MeshRenderer targetRenderer;
    private TMP_Text costText;
    private TMP_Text objectText;

    int selectedMachine;

    private void Start()
    {
        selectedMachine = upgrader == null ? 0 : 1; // 0 --> dropper, 1 --> upgrader
    }

    private int AdjustedUpgradeCost()
    {
        if (isStarterButton)
            return 0;

        int boughtMult = Mathf.Max(0, wallet.totalButtonsBought) + 1;
        int phaseMult = Mathf.Max(1, phaseProgressTracker.phaseNumber);
        int machineLevelMult = (Mathf.Max(0, selectedMachine == 0? dropper.dropperLevel : upgrader.upgraderLevel) * 2);
        int rebirthCostMult = 1 + (Mathf.Max(0, wallet.rebirthLevel) / 2);

        return baseCost * boughtMult * phaseMult * machineLevelMult * rebirthCostMult;
    }
    private int AdjustedCost()
    {
        if (isStarterButton)
            return 0;

        int boughtMult = Mathf.Max(0, wallet.totalButtonsBought) + 1;
        int phaseMult = Mathf.Max(1, phaseProgressTracker.phaseNumber);
        int rebirthCostMult = 1 + (Mathf.Max(0, wallet.rebirthLevel) / 2);

        return baseCost * boughtMult * phaseMult * rebirthCostMult;
    }
    
    public void ResetButtons()
    { bought = false; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canBuy)
            {
                if (!bought)
                {
                    if (selectedMachine == 0)
                        dropper.Upgrade();
                    else
                        upgrader.Upgrade();

                    machine.SetActive(true);
                    wallet.RemoveMoney(AdjustedCost());
                    phaseProgressTracker.CounterUp();
                    bought = true;
                }

                else
                {
                    if (selectedMachine == 0)
                    {
                        if (dropper.dropperLevel < 5)
                        { 
                            wallet.RemoveMoney(AdjustedUpgradeCost());
                            dropper.Upgrade();
                        }
                        else
                        {
                            wallet.RemoveMoney(AdjustedUpgradeCost());
                            dropper.Upgrade();
                            gameObject.SetActive(false);
                        }
                    }
                    else if (selectedMachine == 1)
                    {
                        if (upgrader.upgraderLevel < 3)
                        {
                            wallet.RemoveMoney(AdjustedCost());
                            upgrader.Upgrade();
                        }
                        else
                        {
                            wallet.RemoveMoney(AdjustedCost());
                            upgrader.Upgrade();
                            gameObject.SetActive(false);
                        }
                    }
                }
                AudioManager.Instance?.PlayButtonSound();
                
                if (!isStarterButton)
                    wallet.ButtonBought();

                isStarterButton = false;
                wallet.AddToTotal();

                if (phaseProgressTracker.counter == phaseProgressTracker.buttonsNeeded)
                {
                    nextPhase.SetActive(true);
                    phaseProgressTracker.CounterReset();
                    Debug.Log($"COUNTER: {phaseProgressTracker.counter}");
                }
            }
            else
                Debug.Log("NOT ENOUGH MONEY");
        }
    }
    private void OnTriggerStay(Collider other)
    {
        return;
    }

    void Update()
    {
        targetRenderer = GetComponentInChildren<MeshRenderer>();

        TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text tmp in texts)
        {
            if (tmp.name == "CostText")
                costText = tmp;
            else if (tmp.name == "ObjectText")
                objectText = tmp;
        }

        if (!bought)
            costText.text = $"${AdjustedCost()}";
        else
            costText.text = $"${AdjustedUpgradeCost()}";

        if (objectText != null)
        {
            string label = "null";

            if (selectedMachine == 0)
                label = dropper.ToString();
            else
                label = upgrader.ToString();

            objectText.text = label;
        }

        if (targetRenderer == null || materials == null || materials.Length < 2)
            return;

        if (!bought)
            canBuy = (wallet.money >= AdjustedCost());
        else
            canBuy = (wallet.money >= AdjustedUpgradeCost());
        targetRenderer.material = canBuy ? materials[1] : materials[0];
    }
}
