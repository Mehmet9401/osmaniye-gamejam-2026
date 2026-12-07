using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    public int gridSize = 4;
    public GameObject tilePrefab;
    public Transform gridParent;

    [Header("UI")]
    public Text movesText;
    public Text timerText;

    private List<GameObject> tiles = new List<GameObject>();
    private int moveCount = 0;
    private float elapsedTime = 0f;
    private bool gameActive = false;

    void Start()
    {
        GeneratePuzzle();
        gameActive = true;
    }

    void Update()
    {
        if (!gameActive) return;

        elapsedTime += Time.deltaTime;
        timerText.text = "Süre: " + Mathf.FloorToInt(elapsedTime) + "s";
    }

    void GeneratePuzzle()
    {
        for (int i = 0; i < gridSize * gridSize; i++)
        {
            GameObject tile = Instantiate(tilePrefab, gridParent);
            tile.name = "Tile_" + i;
            tiles.Add(tile);
        }
        ShuffleTiles();
        Debug.Log("Bulmaca oluşturuldu!");
    }

    void ShuffleTiles()
    {
        for (int i = tiles.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Vector3 temp = tiles[i].transform.position;
            tiles[i].transform.position = tiles[randomIndex].transform.position;
            tiles[randomIndex].transform.position = temp;
        }
    }

    public void OnTileClicked(GameObject tile)
    {
        moveCount++;
        movesText.text = "Hamle: " + moveCount;

        if (CheckWinCondition())
        {
            gameActive = false;
            Debug.Log("Kazandın! Hamle: " + moveCount + " Süre: " + Mathf.FloorToInt(elapsedTime) + "s");
        }
    }

    bool CheckWinCondition()
    {
        for (int i = 0; i < tiles.Count; i++)
        {
            if (tiles[i].name != "Tile_" + i)
                return false;
        }
        return true;
    }

    public void RestartPuzzle()
    {
        moveCount = 0;
        elapsedTime = 0f;
        gameActive = true;
        ShuffleTiles();
    }
}
