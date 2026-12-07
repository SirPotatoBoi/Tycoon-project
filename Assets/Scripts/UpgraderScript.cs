using TMPro;
using UnityEngine;

public class UpgraderScript : MonoBehaviour
{
    public int upgraderLevel = 1;
    public TMP_Text valueText;

    void Awake()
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
}
