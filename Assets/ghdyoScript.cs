using UnityEngine;

public class ghdyoScript : MonoBehaviour {

	public KMSelectable[] buttons;
	public TextMesh text;
	public TextMesh[] monsterTexts;
	
	public KMAudio Audio;
	public AudioClip[] audioClips;

	private bool isSolved;
	public GameObject jevil;
	
	static int ModuleIdCounter = 1;
	int ModuleId;
	
	void Awake() { ModuleId = ModuleIdCounter++; }
	
	// Use this for initialization
	void Start ()
	{
		jevil.SetActive(false);
		Maze maze = new Maze(5, ModuleId);
		text.text = maze.player.coordinate.toStringWithDirection(maze.player.front);

		foreach (Cell[][] plane in maze.grid)
			foreach (Cell[] line in plane)
				foreach (Cell cell in line)
					Debug.LogFormat("[ghdyo1 #{2}] {0}: {1}", cell.coordinate.toString(), cell.neighbors.toString(), ModuleId);
		
		for (int i=0; i<maze.monsters.Length; i++) monsterTexts[i].text = maze.monsters[i].coordinate.toString();
		buttons[0].OnInteract += delegate
		{
			if (isSolved) return false; maze.player.turn("UP");    text.text = maze.player.coordinate.toStringWithDirection(maze.player.front); return false;};
		buttons[1].OnInteract += delegate
		{
			if (isSolved) return false; maze.player.turn("DOWN");  text.text = maze.player.coordinate.toStringWithDirection(maze.player.front); return false;};
		buttons[2].OnInteract += delegate
		{
			if (isSolved) return false; maze.player.turn("RIGHT"); text.text = maze.player.coordinate.toStringWithDirection(maze.player.front); return false;};
		buttons[3].OnInteract += delegate
		{
			if (isSolved) return false; maze.player.turn("LEFT");  text.text = maze.player.coordinate.toStringWithDirection(maze.player.front); return false;};
		buttons[4].OnInteract += delegate
		{
			if (isSolved) return false;
			maze.movePlayer(); 
			text.text = maze.player.coordinate.toStringWithDirection(maze.player.front);
			for (int i=0; i<maze.monsters.Length; i++) monsterTexts[i].text = maze.monsters[i].coordinate.toString();
			//Debug.Log(maze.grid[maze.player.coordinate.x][maze.player.coordinate.y][maze.player.coordinate.z].neighbors.toString());

			if (maze.MESSAGE == -1)
			{
				isSolved = true;
				maze.MESSAGE = 0;
				jevil.SetActive(true);
				Audio.HandlePlaySoundAtTransform(audioClips[0].name, transform);
				GetComponent<KMBombModule>().HandlePass();
				
			}
			else if (maze.MESSAGE == 1)
			{
				maze.MESSAGE = 0;
				Audio.HandlePlaySoundAtTransform(audioClips[1].name, transform);
			}
			return false;
		};
		
	}
}
