using System.Reflection.Metadata.Ecma335;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class DropperScript : MonoBehaviour
{
    public int dropperLevel { get; private set; }
    public GameObject cube;
    public Transform cubeSpawnPoint;

    [Header("Upgrade Visuals")]
    public MeshRenderer[] machineParts;
    public Material upgradedMaterial;
    public Material defaultMaterial;
    private int upgradeIndex = 0;

    private float dropInterval = 5.0f;
    private float timer = 0.0f;
    private bool bought = false;
    private bool maxLevel = false;

    private TMP_Text machineLevelLabel { get; set; }
    private TMP_Text machineStatsLabel { get; set; }

    private void Awake()
    {
        RefreshLabels();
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

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= dropInterval)
        {
            timer -= dropInterval; // or timer = 0.0f;
            DropItem();
        }

        machineLevelLabel.text = $"Dropper Lvl {dropperLevel}";
        machineStatsLabel.text = $"Value: ${dropperLevel * 5}\n Speed: {dropInterval:f1}";
    }

    void DropItem()
    {
        GameObject spawnedCube = Instantiate(cube, cubeSpawnPoint.position, cubeSpawnPoint.rotation);

        if (spawnedCube.TryGetComponent<CubeValue>(out CubeValue cubeValue))
        { 
            cubeValue.SetValue(dropperLevel * 5);
            if (maxLevel)
                spawnedCube.GetComponent<MeshRenderer>().material = upgradedMaterial;
        }
        else
            Debug.Log("CUBE: MISSING SCRIPT");

        AudioManager.Instance?.PlayDropperSound();
    }

    public void Upgrade()
    {
        dropperLevel++;
        dropInterval /= 1.25f;

        if (!bought)
            { bought = true; return; }

        machineParts[upgradeIndex].material = upgradedMaterial;
        upgradeIndex++;

        if (upgradeIndex == 5)
            maxLevel = true;
    }

    public void ResetLevel()
    {
        dropperLevel = 0;
        dropInterval = 5.0f;

        maxLevel = false;
        bought = false;

        upgradeIndex = 0;
        foreach (var item in machineParts)
            item.material = defaultMaterial;
    }

    public override string ToString()
    {
        return dropperLevel == 0 ? "Buy New Dropper" : $"Buy Dropper Lvl {dropperLevel + 1}";
    }
}
