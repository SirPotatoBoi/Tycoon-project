using System.Reflection.PortableExecutable;
using TMPro;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public enum MachineType
    {
        Dropper,
        Upgrader,
        Conveyor
    }

    [Header("Machine, level and base cost")]
    public GameObject machine;
    public int baseCost = 20;
    public MachineType machineType;

    [Header("Refferences")]
    private DropperScript dropper;
    private UpgraderScript upgrader;
    private PhaseButtonCounter conveyor;
    private PlayerWallet wallet;

    [Header("Next Phase")]
    public GameObject nextPhase;
    private PhaseButtonCounter phaseProgressTracker;

    [Header("Misc")]
    public Material[] materials; // index 0 = red/locked, index 1 = green/canBuy
    public bool isStarterButton = false;

    private bool canBuy = false;
    private bool bought = false;
    private MeshRenderer targetRenderer;
    private TMP_Text costText;
    private TMP_Text objectText;

    private void Start()
    {
        SyncMachineReferences();
        wallet = FindAnyObjectByType<PlayerWallet>();

        phaseProgressTracker = nextPhase.GetComponent<PhaseButtonCounter>();
    }

    private long AdjustedUpgradeCost()
    {
        if (isStarterButton)
            return 0;

        int currentLevel = 0;

        switch (machineType)
        {
            case MachineType.Dropper:
                if (dropper != null)
                    currentLevel = dropper.dropperLevel;
                break;

            case MachineType.Upgrader:
                if (upgrader != null)
                    currentLevel = upgrader.upgraderLevel;
                break;

            case MachineType.Conveyor:
                if (conveyor != null)
                    currentLevel = conveyor.phaseNumber;
                break;
        }

        long boughtMult = Mathf.Max(0, wallet.totalButtonsBought) + 1;
        long phaseMult = Mathf.Max(1, phaseProgressTracker.phaseNumber);
        long machineLevelMult = (Mathf.Max(0, currentLevel) * 2);
        long rebirthCostMult = 1 + (Mathf.Max(0, wallet.rebirthLevel) / 2);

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

    private void SyncMachineReferences()
    {
        dropper = null;
        upgrader = null;
        conveyor = null;

        if (machine == null)
        { Debug.Log("BUTTON: NO MACHINE ASSIGNED"); return; }

        switch (machineType)
        {
            case MachineType.Dropper:
                machine.TryGetComponent(out dropper);
                break;

            case MachineType.Upgrader:
                machine.TryGetComponent(out upgrader);
                break;

            case MachineType.Conveyor:
                machine.TryGetComponent(out conveyor);
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canBuy)
            {
                if (!bought)
                {
                    switch (machineType)
                    {
                        case MachineType.Dropper:
                            dropper.Upgrade();
                            break;

                        case MachineType.Upgrader:
                            upgrader.Upgrade();
                            break;

                        case MachineType.Conveyor:
                            gameObject.SetActive(false);
                            break;
                    }

                    machine.SetActive(true);
                    wallet.RemoveMoney(AdjustedCost());
                    phaseProgressTracker.CounterUp();
                    bought = true;
                }

                else
                {
                    switch(machineType)
                    {
                        case MachineType.Dropper:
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
                            break;

                        case MachineType.Upgrader:
                            if (upgrader.upgraderLevel < 3)
                            {
                                wallet.RemoveMoney(AdjustedUpgradeCost());
                                upgrader.Upgrade();
                            }
                            else
                            {
                                wallet.RemoveMoney(AdjustedUpgradeCost());
                                upgrader.Upgrade();
                                gameObject.SetActive(false);
                            }
                            break;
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
            costText.text = AdjustedCost().ToString("$#,##0");
        else
            costText.text = AdjustedUpgradeCost().ToString("$#,##0");

        if (objectText != null)
        {
            string label = "null";

            switch (machineType)
            {
                case MachineType.Dropper:
                    label = dropper.ToString();
                    break;

                case MachineType.Upgrader:
                    label = upgrader.ToString();
                    break;

                case MachineType.Conveyor:
                    label = "Buy New Conveyor";
                    break;
            }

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
