using TMPro;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    [Header("Machine and cost")]
    public GameObject machine;
    public int cost;

    [Header("Refferences")]
    public PlayerWallet wallet;

    [Header("Next Phase")]
    public GameObject nextPhase;
    public PhaseButtonCounter phaseProgressTracker;

    [Header("Misc")]
    public Material[] materials; // index 0 = red/locked, index 1 = green/canBuy

    private bool canBuy = false;
    private MeshRenderer targetRenderer;
    private TMP_Text costText;
    private TMP_Text objectText;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canBuy)
            {
                machine.SetActive(true);
                wallet.RemoveMoney(cost);
                gameObject.SetActive(false);
                phaseProgressTracker.CounterUp();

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

    void Awake()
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
            costText.text = $"${cost}";

        if (objectText != null)
        {
            string label = (machine != null && !string.IsNullOrWhiteSpace(machine.name))
                    ? machine.name
                    : "Item";
            objectText.text = label;
        }
    }

    void Update()
    {
        if (targetRenderer == null || materials == null || materials.Length < 2)
            return;

        canBuy = (wallet.money >= cost);
        targetRenderer.material = canBuy ? materials[1] : materials[0];
    }
}
