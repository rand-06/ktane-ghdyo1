using UnityEngine;

public class Player
{
    public Vector3Int coordinate;
    public Vector3Int front;
    private Vector3Int right;
    private Vector3Int up;

    public Player(Vector3Int coordinate)
    {
        this.coordinate = coordinate;
        front = new Vector3Int(0, 1, 0);
        right = new Vector3Int(1, 0, 0);
        up = new Vector3Int(0, 0, 1);
    }

    public void turn(string direction)
    {
        var temp = front;
        switch (direction.ToUpper())
        {
            case "RIGHT": { front = right;      right = temp * -1; break; }
            case "LEFT":  { front = right * -1; right = temp;      break; }
            case "UP":    { front = up;         up = temp*-1;      break; }
            case "DOWN":  { front = up * -1;    up = temp;         break; }
        }
    }
}