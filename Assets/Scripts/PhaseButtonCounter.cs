using UnityEngine;

public class PhaseButtonCounter : MonoBehaviour
{
    public int buttonCount = 0;
    public int counter { get; private set; }

    public void CounterUp()
    {  counter++; }

    public void CounterReset()
    { counter = 0; }
}
