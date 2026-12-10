using UnityEngine;

public class DropperScript : MonoBehaviour
{
    public int dropperLevel = 1;
    public GameObject cube;
    public Transform cubeSpawnPoint;

    [SerializeField] private float dropInterval = 5.0f;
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
}
