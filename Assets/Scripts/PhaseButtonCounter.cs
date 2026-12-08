using UnityEngine;

public class PhaseButtonCounter : MonoBehaviour
{
    public int phaseNumber = 1;
    public int buttonsNeeded = 0;

    public int counter { get; private set; }

    public void CounterUp()
    {  counter++; }

    public void CounterReset()
    { counter = 0; }
}
