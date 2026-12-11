using TMPro;
using UnityEngine;

public class RebirthButton : MonoBehaviour
{
    [Header("Rebirth Info")]
    public long baseCost;

    [Header("Refferences")]
    public PlayerWallet wallet;
    public TMP_Text costLabel;

    [Header("Rebirth stuff")]
    public GameObject[] upgraders;
    public GameObject[] droppers;
    public GameObject[] buttons;
    public GameObject[] phaseContainers;
    public GameObject[] phases;
    public ButtonScript starterButton;

    [Header("Misc")]
    public Material[] materials; // index 0 = red/locked, index 1 = purple/canBuy

    private bool canBuy = false;
    private MeshRenderer targetRenderer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (canBuy)
            {
                ClearCubes();
                Rebirth();
                
                if (!wallet.hasInfMoney)
                    wallet.SetMoney(0);
            }
        }
    }

    private void Rebirth()
    {
        foreach (var item in upgraders) // sets all upgraders to inactive
        { item.SetActive(false); }

        foreach (var item in droppers) // sets all droppers to inactive
        { item.SetActive(false); }

        foreach (var item in phaseContainers) // sets all phase containers to inactive
        { item.SetActive(false); }

        foreach(var item in phases) // sets all phases to inactive
        {  item.SetActive(false); }

        foreach(var item in buttons) // sets all button to active again
        {  item.SetActive(true); }

        ResetAllMachines();
        wallet.addRebirth();
        starterButton.isStarterButton = true;
        wallet.ResetTotal();
        wallet.ResetButtons();
    }

    private void ClearCubes()
    {
        CubeValue[] cubes = FindObjectsByType<CubeValue>();

        foreach (var item in cubes)
        { Destroy(item.gameObject); }
    }

    private void ResetAllMachines()
    {
        foreach (var item in upgraders)
        { item.GetComponent<UpgraderScript>().ResetLevel(); }

        foreach (var item in droppers)
        { item.GetComponent<DropperScript>().ResetLevel(); }

        foreach (var item in buttons)
        { item?.GetComponent<ButtonScript>().ResetButtons(); }
    }

    private long AdjustCost()
    {
        long temp = baseCost * ((wallet.rebirthLevel + 2) / 2);
        return temp <= 0 ? baseCost : temp;
    }

    private void Awake()
    {
        targetRenderer = GetComponentInChildren<MeshRenderer>();
    }

    private void Update()
    {
        if (targetRenderer == null || materials == null || materials.Length < 2)
            return;

        costLabel.text = AdjustCost().ToString("$#,##0");
        canBuy = (wallet.money >= AdjustCost());
        targetRenderer.material = canBuy ? materials[1] : materials[0];
    }
}
