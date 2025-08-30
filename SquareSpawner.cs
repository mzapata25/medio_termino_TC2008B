using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SquareSpawner : MonoBehaviour
{
    public GameObject squarePrefab;
    public float spawnInterval = 0.1f;
    
    private float timeSinceLastSpawn = 0f;

    public Text bulletCountText;

    private int activeSquares = 0;

    public float spawnDistance = 3f;
    public int spawnCount = 5;

    private bool startStarMovement = false;
    private bool startRandomMovement = false;
    private float starSpawnTime = 10f;
    private float startRandomTime = 20f;
    private float timeElapsed = 0f;

    public Vector3 targetPos = new Vector3(350f, 400f, 0);

    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;
        timeElapsed += Time.deltaTime;

        if (timeSinceLastSpawn >= spawnInterval && !startStarMovement)
        {
            SpawnCrossPattern();
            timeSinceLastSpawn = 0f;
        }

        if (timeElapsed >= starSpawnTime && !startRandomMovement)
        {
            startStarMovement = true;
            SpawnStar();
        }

        if (timeElapsed >= startRandomTime)
        {
            startRandomMovement = true;
            SpawnRandom();
        }


        if(timeElapsed >= 0f)

        UpdateBulletCountDisplay();
    }

    void SpawnCrossPattern()
    {
        SpawnSquaresInDirection(Vector3.up);
        SpawnSquaresInDirection(Vector3.down);
        SpawnSquaresInDirection(Vector3.left);
        SpawnSquaresInDirection(Vector3.right);
    }

    void SpawnStar()
    {
        SpawnStarPattern(Vector3.up);
        SpawnStarPattern(Vector3.down);
        SpawnStarPattern(Vector3.left);
        SpawnStarPattern(Vector3.right);
    }

    void SpawnRandom()
    {
        SpawnRandomPattern(Vector3.up);
        SpawnRandomPattern(Vector3.down);
        SpawnRandomPattern(Vector3.left);
        SpawnRandomPattern(Vector3.right);
    }

void SpawnSquaresInDirection(Vector3 direction)
{
    Vector3 spawnPosition = transform.position;

    for (int i = 1; i <= spawnCount; i++)
    {
        Vector3 offset = direction * i * spawnDistance;
        Vector3 spawnPos = spawnPosition + offset;

        GameObject newSquare = Instantiate(squarePrefab, spawnPos, Quaternion.identity);
        newSquare.transform.parent = transform;

        activeSquares++;

        Vector3 target = GetTargetPosition(direction, spawnPosition);

        newSquare.GetComponent<Square>().StartMovement(target, OnSquareDestroyed);
    }
}
private Vector3 GetTargetPosition(Vector3 direction, Vector3 spawnPosition)
{
    Vector3 target = spawnPosition;

    if (direction == Vector3.up)
    {
        target = new Vector3(spawnPosition.x, spawnPosition.y + 800f, spawnPosition.z);
    }
    else if (direction == Vector3.down)
    {
        target = new Vector3(spawnPosition.x, spawnPosition.y - 800f, spawnPosition.z);
    }
    else if (direction == Vector3.left)
    {
        target = new Vector3(spawnPosition.x - 800f, spawnPosition.y, spawnPosition.z);
    }
    else if (direction == Vector3.right)
    {
        target = new Vector3(spawnPosition.x + 800f, spawnPosition.y, spawnPosition.z);
    }

    return target;
}

private Vector3 GetTargetPositionStar(Vector3 direction, Vector3 spawnPosition)
{
    Vector3 target = spawnPosition;

    if (direction == Vector3.up)
    {
        target = new Vector3(spawnPosition.x + 800f, spawnPosition.y + 800f, spawnPosition.z);
    }
    else if (direction == Vector3.down)
    {
        target = new Vector3(spawnPosition.x - 800f, spawnPosition.y - 800f, spawnPosition.z);
    }
    else if (direction == Vector3.left)
    {
        target = new Vector3(spawnPosition.x - 800f, spawnPosition.y + 800f, spawnPosition.z);
    }
    else if (direction == Vector3.right)
    {
        target = new Vector3(spawnPosition.x + 800f, spawnPosition.y - 800f, spawnPosition.z);
    }

    return target;
}

private Vector3 GetTargetPositionRandom(Vector3 direction, Vector3 spawnPosition)
{
    int randomUp_One = UnityEngine.Random.Range(0,800);
    int randomUp_Two = UnityEngine.Random.Range(0,800);
    int randomDown_One = UnityEngine.Random.Range(-800,0);
    int randomDown_Two = UnityEngine.Random.Range(-800,0);
    int randomLeft_One = UnityEngine.Random.Range(-800,0);
    int randomLeft_Two = UnityEngine.Random.Range(0,800);
    int randomRight_One = UnityEngine.Random.Range(0,800);
    int randomRight_Two = UnityEngine.Random.Range(-800,0);
    Vector3 target = spawnPosition;

    if (direction == Vector3.up)
    {
        target = new Vector3(spawnPosition.x + randomUp_One, spawnPosition.y + randomUp_Two, spawnPosition.z);
    }
    else if (direction == Vector3.down)
    {
        target = new Vector3(spawnPosition.x + randomDown_One, spawnPosition.y + randomDown_Two, spawnPosition.z);
    }
    else if (direction == Vector3.left)
    {
        target = new Vector3(spawnPosition.x + randomLeft_One, spawnPosition.y + randomLeft_Two, spawnPosition.z);
    }
    else if (direction == Vector3.right)
    {
        target = new Vector3(spawnPosition.x + randomRight_One, spawnPosition.y + randomRight_Two , spawnPosition.z);
    }

    return target;
}

void SpawnStarPattern(Vector3 direction)
{    Vector3 spawnPosition = transform.position;
    for (int i = 1; i <= spawnCount; i++)
    {
        Vector3 offset = direction * i * spawnDistance;
        Vector3 spawnPos = spawnPosition + offset;

        GameObject newSquare = Instantiate(squarePrefab, spawnPos, Quaternion.identity);
        newSquare.transform.parent = transform;

        activeSquares++;

        Vector3 target = GetTargetPositionStar(direction, spawnPosition);

        newSquare.GetComponent<Square>().StartMovement(target, OnSquareDestroyed);
    }
}

void SpawnRandomPattern(Vector3 direction)
{   Vector3 spawnPosition = transform.position;
    for (int i = 1; i <= spawnCount; i++)
    {
        Vector3 offset = direction * i * spawnDistance;
        Vector3 spawnPos = spawnPosition + offset;

        GameObject newSquare = Instantiate(squarePrefab, spawnPos, Quaternion.identity);
        newSquare.transform.parent = transform;

        activeSquares++;

        Vector3 target = GetTargetPositionRandom(direction, spawnPosition);

        newSquare.GetComponent<Square>().StartMovement(target, OnSquareDestroyed);
    }
}


    void UpdateBulletCountDisplay()
    {
        if (bulletCountText != null)
        {
            bulletCountText.text = $"Balas: {activeSquares}";
        }
    }

    public void OnSquareDestroyed()
    {
        activeSquares--;
    }
}
