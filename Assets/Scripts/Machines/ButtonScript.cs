using TMPro;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    [Header("Machine, level and base cost")]
    public GameObject machine;
    public int machineLevel;
    public int baseCost = 20;

    [Header("Refferences")]
    public PlayerWallet wallet;

    [Header("Next Phase")]
    public GameObject nextPhase;
    public PhaseButtonCounter phaseProgressTracker;

    [Header("Misc")]
    public Material[] materials; // index 0 = red/locked, index 1 = green/canBuy
    public bool isStarterButton = false;

    private bool canBuy = false;
    private MeshRenderer targetRenderer;
    private TMP_Text costText;
    private TMP_Text objectText;

    private int AdjustedCost()
    {
        if (isStarterButton)
            return 0;

        int boughtMult = Mathf.Max(0, wallet.buttonsBought) + 1;
        int phaseMult = Mathf.Max(1, phaseProgressTracker.phaseNumber);
        int machineLevelMult = (Mathf.Max(0, machineLevel));
        int rebirthCostMult = 1 + (Mathf.Max(0, wallet.rebirthLevel) / 2);

        return baseCost * boughtMult * phaseMult * machineLevelMult * rebirthCostMult;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canBuy)
            {
                machine.SetActive(true);
                wallet.RemoveMoney(AdjustedCost());
                gameObject.SetActive(false);
                phaseProgressTracker.CounterUp();
                AudioManager.Instance?.PlayButtonSound();
                
                if (!isStarterButton)
                    wallet.ButtonBought();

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

    //void Awake()
    //{
    //    targetRenderer = GetComponentInChildren<MeshRenderer>();

    //    TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
    //    foreach (TMP_Text tmp in texts)
    //    {
    //        if (tmp.name == "CostText")
    //            costText = tmp;
    //        else if (tmp.name == "ObjectText")
    //            objectText = tmp;
    //    }

    //    if (costText != null)
    //        costText.text = $"${cost}";

    //    if (objectText != null)
    //    {
    //        string label = (machine != null && !string.IsNullOrWhiteSpace(machine.name))
    //                ? machine.name
    //                : "Item";
    //        objectText.text = label;
    //    }
    //}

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

        if (costText != null)
            costText.text = $"${AdjustedCost()}";

        if (objectText != null)
        {
            string label = (machine != null && !string.IsNullOrWhiteSpace(machine.name))
                    ? machine.name
                    : "Item";
            objectText.text = label;
        }

        if (targetRenderer == null || materials == null || materials.Length < 2)
            return;

        canBuy = (wallet.money >= AdjustedCost());
        targetRenderer.material = canBuy ? materials[1] : materials[0];
    }
}
