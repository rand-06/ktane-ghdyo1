using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Monster
{
    public Vector3Int coordinate;
    public Monster(Vector3Int coordinate)
    {
        this.coordinate = coordinate;
    }
}

public class Maze
{
    public int MESSAGE;
    
    public Cell[][][] grid;
    private readonly int dimension;
    public Player player;
    public Monster[] monsters;
    private int moves;
    public List<Vector3Int> keys;
    private bool toExit;
    private int ModuleId;
    public Maze(int dimension, int ModuleId)
    {
        this.dimension = dimension;
        this.ModuleId = ModuleId;
        createNewMaze();
        convertToBraided();
        clearRepeats();
        monsters = new[]
        {
            new Monster(new Vector3Int(0,0,0)),
            new Monster(new Vector3Int(dimension-1,dimension-1,dimension-1))
        };
        keys = new List<Vector3Int>
        {
            new Vector3Int((dimension - 1) / 4, (dimension - 1) / 4, 3 * (dimension - 1) / 4),
            new Vector3Int((dimension - 1) / 4, 3 * (dimension - 1) / 4, (dimension - 1) / 4),
            new Vector3Int(3 * (dimension - 1) / 4, (dimension - 1) / 4, (dimension - 1) / 4)
        };
        toExit = false;
        
        solver();
    }

    private Vector3Int getRandomUnvisitedNeighbor(Vector3Int c)
    {
        List<Vector3Int> unvisitedNeighbors = new List<Vector3Int>();

        if (c.x != 0)             { if (!grid[c.x-1][c.y][c.z].isVisited) unvisitedNeighbors.Add(c + new Vector3Int(-1,0,0));}
        if (c.y != 0)             { if (!grid[c.x][c.y-1][c.z].isVisited) unvisitedNeighbors.Add(c + new Vector3Int(0,-1,0));}
        if (c.z != 0)             { if (!grid[c.x][c.y][c.z-1].isVisited) unvisitedNeighbors.Add(c + new Vector3Int(0,0,-1));}
        if (c.x != dimension - 1) { if (!grid[c.x+1][c.y][c.z].isVisited) unvisitedNeighbors.Add(c + new Vector3Int( 1,0,0));}
        if (c.y != dimension - 1) { if (!grid[c.x][c.y+1][c.z].isVisited) unvisitedNeighbors.Add(c + new Vector3Int(0, 1,0));}
        if (c.z != dimension - 1) { if (!grid[c.x][c.y][c.z+1].isVisited) unvisitedNeighbors.Add(c + new Vector3Int(0,0, 1));}
        return unvisitedNeighbors.Any() ? unvisitedNeighbors.PickRandom() : c;
    }

    private void clearRepeats()
    {
        foreach (Cell[][] plane in grid)
            foreach (Cell[] line in plane)
                foreach (Cell cell in line)
                    cell.neighbors = cell.neighbors.Distinct().ToList();
    }
    
    private int amountOfUnvisitedNeighbors(Vector3Int coordinates)
    {
        int ans = 0;
        if (coordinates.x != 0) { if (!grid[coordinates.x-1][coordinates.y][coordinates.z].isVisited) ans++; }
        if (coordinates.y != 0) { if (!grid[coordinates.x][coordinates.y-1][coordinates.z].isVisited) ans++; }
        if (coordinates.z != 0) { if (!grid[coordinates.x][coordinates.y][coordinates.z-1].isVisited) ans++; }
        if (coordinates.x != dimension - 1) { if (!grid[coordinates.x+1][coordinates.y][coordinates.z].isVisited) ans++; }
        if (coordinates.y != dimension - 1) { if (!grid[coordinates.x][coordinates.y+1][coordinates.z].isVisited) ans++; }
        if (coordinates.z != dimension - 1) { if (!grid[coordinates.x][coordinates.y][coordinates.z+1].isVisited) ans++; }
        return ans;
    }
    
    private bool singleIteration(ref Vector3Int c, ref Stack<Vector3Int> stack)
    {
        if (amountOfUnvisitedNeighbors(c) == 0)
        {
            stack.Pop();
            if (!stack.Any()) return false;
            c = stack.Peek();
        }
        else
        {
            Vector3Int n = getRandomUnvisitedNeighbor(c);
            if (n == c) return false;
            Cell.connectCells(
                ref grid[c.x][c.y][c.z], 
                ref grid[n.x][n.y][n.z]
                );
            c = n;
            grid[c.x][c.y][c.z].isVisited = true;
            stack.Push(c);
        }
        return true;
    }

    private void createNewMaze()
    {
        grid = new Cell[dimension][][];
        for (int i = 0; i < dimension; i++)
        {
            grid[i] = new Cell[dimension][];
            for (int j = 0; j < dimension; j++)
            {
                grid[i][j] = new Cell[dimension];
                for (int k = 0; k < dimension; k++)
                {
                    grid[i][j][k] = new Cell(new Vector3Int(i, j, k));
                }
            }
        }
        Stack<Vector3Int> stack = new Stack<Vector3Int>();
        Vector3Int startingCell = new Vector3Int((dimension-1)/2,(dimension-1)/2,(dimension-1)/2);
        stack.Push(startingCell);
        player = new Player(startingCell);
        Vector3Int currentCell = new Vector3Int(startingCell.x, startingCell.y, startingCell.z);
        grid[currentCell.x][currentCell.y][currentCell.z].isVisited = true;
        while (singleIteration(ref currentCell, ref stack));
    }

    private Vector3Int getRandomNondeadCell(Vector3Int c)
    {
        List<Vector3Int> ans = new List<Vector3Int>();
        if (c.x != 0)             { if (grid[c.x-1][c.y][c.z].neighbors.Count!=1) ans.Add(c + new Vector3Int(-1,0,0)); }
        if (c.y != 0)             { if (grid[c.x][c.y-1][c.z].neighbors.Count!=1) ans.Add(c + new Vector3Int(0,-1,0)); }
        if (c.z != 0)             { if (grid[c.x][c.y][c.z-1].neighbors.Count!=1) ans.Add(c + new Vector3Int(0,0,-1)); }
        if (c.x != dimension - 1) { if (grid[c.x+1][c.y][c.z].neighbors.Count!=1) ans.Add(c + new Vector3Int( 1,0,0)); }
        if (c.y != dimension - 1) { if (grid[c.x][c.y+1][c.z].neighbors.Count!=1) ans.Add(c + new Vector3Int(0, 1,0)); }
        if (c.z != dimension - 1) { if (grid[c.x][c.y][c.z+1].neighbors.Count!=1) ans.Add(c + new Vector3Int(0,0, 1)); }
        return ans.Any() ? ans.PickRandom() : c;
    }

    private void convertToBraided()
    {
        List<Vector3Int> deadEnds = new List<Vector3Int>();
        for (int i = 0; i < dimension; i++) 
        for (int j = 0; j < dimension; j++) 
        for (int k = 0; k < dimension; k++)
            if (grid[i][j][k].neighbors.Count == 1) deadEnds.Add(new Vector3Int (i, j, k ));
        foreach (var t in deadEnds)
        {
            Vector3Int c = getRandomNondeadCell(t);
            if (c != t) Cell.connectCells(
                    ref grid[t.x][t.y][t.z],
                    ref grid[c.x][c.y][c.z]);
        }
    }

    private int[][][] distances(Vector3Int coordinate)
    {
        int[][][] ans = new int[dimension][][];
        for (int i = 0; i < dimension; i++)
        {
            ans[i] = new int[dimension][];
            for (int j = 0; j < dimension; j++)
            {
                ans[i][j] = new int[dimension];
                for (int k = 0; k < dimension; k++)
                {
                    ans[i][j][k] = -1;
                }
            }
        }
        ans[coordinate.x][coordinate.y][coordinate.z] = 0;
        List<Vector3Int> currentCells = new List<Vector3Int> { coordinate };
        while (currentCells.Count > 0)
        {
            List<Vector3Int> temp = new List<Vector3Int>();
            foreach (var c in currentCells)
                foreach (var d in grid[c.x][c.y][c.z].neighbors) 
                    if (ans[d.x][d.y][d.z] == -1)
                    {
                        ans[d.x][d.y][d.z] = ans[c.x][c.y][c.z] + 1;
                        temp.Add(d);
                    }
            currentCells = temp;
        }
        return ans;
    }

    public void movePlayer()
    {
        if (this.atCoordinate(player.coordinate).neighbors.Contains(player.coordinate + player.front))
        {
            player.coordinate += player.front;
            moves++;
            if (moves % 2 == 0){moveMonsters();}
            checkCollisions();
        }
    }

    private void checkSolvability()
    {
        if (keys.Count == 0)
        {
            if (toExit)
            {
                MESSAGE = -1;
            }
            else
            {
                toExit = true;
                keys.Add(new Vector3Int((dimension-1)/2,(dimension-1)/2,(dimension-1)/2));
            }
        }
        MESSAGE = MESSAGE==-1?-1:1;
    }

    private void checkCollisions()
    {
        foreach (var key in keys.ToList())
        {
            if (key == player.coordinate)
            {
                keys.Remove(key);
                checkSolvability();
            }
        }
        if (monsters.Any(x => x.coordinate == player.coordinate))
        {
            player.coordinate = new Vector3Int((dimension-1)/2,(dimension-1)/2,(dimension-1)/2);
            monsters[0].coordinate = new Vector3Int(0,0,0);
            monsters[1].coordinate = new Vector3Int(dimension-1,dimension-1,dimension-1);
        }
    }

    private void solver()
    {
        var dist = distances(player.coordinate);
        foreach (var key in keys)
        {
            List<Vector3Int> path = new List<Vector3Int>();
            Vector3Int current = key;
            
            while (current != player.coordinate)
            {
                path.Add(current);
                current = grid.atCoordinate(current).neighbors
                    .First(x => dist.atCoordinate(current) - dist.atCoordinate(x) == 1);
            }

            path.Reverse();
            Debug.Log("[ghdyo1 #"+ModuleId+"] "+key.toString()+" ["+dist.atCoordinate(key)+"]: " +path.toString());
        }
}

    private void moveMonsters()
    {
        var distances = this.distances(player.coordinate);
        foreach (var monster in monsters)
        {
            // Basically speaking, if distance between player and a monster is less than 3,
            // monster will go in any valid direction, that will get it closer to the player,
            // else, in random valid direction.
            // However, if there are no valid directions, monster will stay in place.
            monster.coordinate = distances.atCoordinate(monster.coordinate) < 3?
                this.atCoordinate(monster.coordinate).neighbors.Where(
                    cell => distances.atCoordinate(monster.coordinate) - distances.atCoordinate(cell) == 1
                ).ToList().Shuffle().Append(monster.coordinate)[0]
                :
                this.atCoordinate(monster.coordinate).neighbors.Shuffle()[0];
        }
    }
}