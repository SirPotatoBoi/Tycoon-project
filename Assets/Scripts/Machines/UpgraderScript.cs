using TMPro;
using UnityEngine;

public class UpgraderScript : MonoBehaviour
{
    public int upgraderLevel {  get; private set; }
    public TMP_Text valueText;

    void Update()
    {
        if (valueText == null)
            Debug.Log("UPGRADER: MISSING VALUETEXT");
        else
            valueText.text = $"x{upgraderLevel * 2}";

    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Cube")) return;

        if (other.TryGetComponent(out CubeValue cube))
        {
            cube.SetValue(cube.Value * (upgraderLevel*2));
        }
    }

    public void Upgrade()
    { upgraderLevel++; }

    public void ResetLevel()
    { upgraderLevel = 0; }

    public override string ToString()
    {
        return upgraderLevel == 0 ? "Buy New Upgrader" : $"Buy Upgrader Lvl {upgraderLevel + 1}";
    }
}
