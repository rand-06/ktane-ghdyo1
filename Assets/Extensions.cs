using System.Collections.Generic;
using UnityEngine;

public static class Extensions
{
    public static string toString(this Vector3Int c)
    {
        return $"({c.x}, {c.y}, {c.z})";
    }
    
    public static string toStringWithDirection(this Vector3Int c, Vector3Int d)
    {
        int sum = d.x + d.y + d.z;
        string color = sum > 0 ? "#00ff00" : "#ff0000";
        int pos = d.x + 2 * d.y + 3 * d.z;
        switch (pos > 0 ? pos : -pos)
        {
            case 1: return $"(<color={color}>{c.x}</color>, {c.y}, {c.z})";
            case 2: return $"({c.x}, <color={color}>{c.y}</color>, {c.z})";
            case 3: return $"({c.x}, {c.y}, <color={color}>{c.z}</color>)";
            default: return $"({c.x}, {c.y}, {c.z})";
        }
    }
    
    public static string toString(this List<Vector3Int> l)
    {
        string ans = "[";
        foreach (Vector3Int c in l)
            ans+=c.toString() + "; ";
        return ans + "]";
    }

    public static Cell atCoordinate(this Maze maze, Vector3Int coordinate)
    {
        return maze.grid[coordinate.x][coordinate.y][coordinate.z];
    }

    public static T atCoordinate<T>(this T[][][] array, Vector3Int coordinate)
    {
        return array[coordinate.x][coordinate.y][coordinate.z];
    }

    public static List<T> Append<T>(this List<T> list, T element)
    {
        list.Add(element);
        return list;
    }
}