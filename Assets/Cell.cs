using System.Collections.Generic;
using UnityEngine;

public class Cell
{
    public Vector3Int coordinate;
    public List<Vector3Int> neighbors;

    public bool isVisited;

    public Cell(Vector3Int coordinate)
    {
        this.coordinate = coordinate;
        this.neighbors = new List<Vector3Int>();
        this.isVisited = false;
    }
    
    /// <summary>
    /// Connects two cells, making them neighbors. Used for creating a maze.
    /// </summary>
    public static void connectCells(ref Cell cell1, ref Cell cell2)
    {
        cell1.neighbors.Add(cell2.coordinate);
        cell2.neighbors.Add(cell1.coordinate);
    }
}