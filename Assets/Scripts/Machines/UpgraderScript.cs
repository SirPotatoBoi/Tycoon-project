using System;
using TMPro;
using UnityEngine;

public class UpgraderScript : MonoBehaviour
{
    public int upgraderLevel {  get; private set; }

    [Header("Upgrade Visuals")]
    public MeshRenderer[] machineParts;
    public Material[] textures; //0 - DFMaterial, 1 - DFZoneMaterial, 2 - UPMaterial / Gold, 3 - UPZoneMaterial / GoldCubeUpgradedByMaxMachine, 4 RegularCubeUpgradedByMaxMachine
    private int upgradeIndex = 0;
    private bool bought = false;
    private bool maxLevel = false;

    private TMP_Text machineLevelLabel { get; set; }
    private TMP_Text machineStatsLabel { get; set; }

    MeshRenderer currentTexture;

    private void Awake()
    {
        RefreshLabels();
    }

    void Update()
    {
        machineLevelLabel.text = $"Upgrader Lvl {upgraderLevel}";
        machineStatsLabel.text = $"Mult: x{upgraderLevel * 2}";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Cube")) return;

        if (other.TryGetComponent(out CubeValue cube))
        {
            cube.SetValue(cube.Value * (upgraderLevel*2));

            currentTexture = cube.GetComponent<MeshRenderer>();
            if (maxLevel && currentTexture.sharedMaterial.name.Contains("Gold")) // Gold
                cube.GetComponent<MeshRenderer>().material = textures[3]; // GoldCubeUpgradedByMaxMachine
            else if (maxLevel)
                cube.GetComponent<MeshRenderer>().material = textures[4]; // RegularCubeUpgradedByMaxMachine
        }
    }

    public void Upgrade()
    { 
        upgraderLevel++;

        if (!bought)
        { bought = true; return; }

        machineParts[upgradeIndex].material = textures[2]; // UPMaterial
        upgradeIndex++;

        if (upgradeIndex == 3)
        { maxLevel = true; machineParts[2].material = textures[3]; } // UPZoneMaterial
    }

    private void RefreshLabels()
    {
        TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text tmp in texts)
        {
            if (tmp.name == "MachineLvlLabel")
                machineLevelLabel = tmp;
            else if (tmp.name == "MachineStatsLabel")
                machineStatsLabel = tmp;
        }
    }

    public void ResetLevel()
    { 
        upgraderLevel = 0;

        maxLevel = false;
        bought = false;

        upgradeIndex = 0;
        foreach (var item in machineParts)
        {
            if (item.name == "Upgrade zone")
                item.material = textures[1]; // DFZoneMaterial
            else
                item.material = textures[0]; // DFMaterial
        }
    }

    public override string ToString()
    {
        return upgraderLevel == 0 ? "Buy New Upgrader" : $"Buy Upgrader Lvl {upgraderLevel + 1}";
    }
}
