using System.Collections.Generic;
using UnityEngine;

public class CubeValue : MonoBehaviour
{
    private List<string> ignoredTags = new() { "Player", "Cube" };
    public int Value { get; private set; }

    public void SetValue(int value)
    { Value = value; }
}