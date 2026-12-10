using TMPro;
using UnityEngine;

public class RebirthButton : MonoBehaviour
{
    [Header("Rebirth Info")]
    public int baseCost;

    [Header("Refferences")]
    public PlayerWallet wallet;

    [Header("Rebirth stuff")]
    public GameObject[] upgraders;
    public GameObject[] droppers;
    public GameObject[] buttons;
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
                gameObject.SetActive(false);
                ClearCubes();
                Rebirth();
            }
        }
    }

    private void Rebirth()
    {
        foreach (var item in upgraders)
        { item.SetActive(false); }

        foreach (var item in droppers)
        { item.SetActive(false); }

        foreach(var item in phases)
        {  item.SetActive(false); }

        foreach(var item in buttons)
        {  item.SetActive(true); }

        ResetAllMachines();
        wallet.addRebirth();
        starterButton.isStarterButton = true;
        gameObject.SetActive(true);
        wallet.SetMoney(0);
        wallet.ResetTotal();
        wallet.ResetButtons();

        Debug.Log($"Buttons Bought: {wallet.buttonsBought}");
        Debug.Log($"Total Buttons Bought: {wallet.totalButtonsBought}");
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

    private void Awake()
    { targetRenderer = GetComponentInChildren<MeshRenderer>(); }

    private void Update()
    {
        if (targetRenderer == null || materials == null || materials.Length < 2)
            return;

        canBuy = (wallet.money >= baseCost); //adjust later
        targetRenderer.material = canBuy ? materials[1] : materials[0];
    }
}
