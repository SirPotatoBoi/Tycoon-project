using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class DropperScript : MonoBehaviour
{
    public int dropperLevel { get; private set; }
    public GameObject cube;
    public Transform cubeSpawnPoint;

    private float dropInterval = 5.0f;
    private float timer = 0.0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= dropInterval)
        {
            timer -= dropInterval; // or timer = 0.0f;
            DropItem();
        }
    }

    void DropItem()
    {
        GameObject spawnedCube = Instantiate(cube, cubeSpawnPoint.position, cubeSpawnPoint.rotation);

        if (spawnedCube.TryGetComponent<CubeValue>(out CubeValue cubeValue))
        { cubeValue.SetValue(dropperLevel * 5); }
        else
            Debug.Log("CUBE: MISSING SCRIPT");

        AudioManager.Instance?.PlayDropperSound();
    }

    public void Upgrade()
    {
        dropperLevel++;
        dropInterval /= 1.25f;
    }

    public void ResetLevel()
    {
        dropperLevel = 0;
        dropInterval = 5.0f;
    }

    public override string ToString()
    {
        return dropperLevel == 0 ? "Buy New Dropper" : $"Buy Dropper Lvl {dropperLevel + 1}";
    }
}
