using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class fpsshower : MonoBehaviour
{
	public Text tm;

	public Text tm2;

	private int fps;

	private void Start()
	{
		InvokeRepeating("update_fps", 1f, 0.25f);
	}

	private void update_fps()
	{
		tm2.text = "ScreenWidth:" + Screen.width + " ScreenHeight:" + Screen.height;
		tm.text = "FPS:" + fps * 4 + "  in scene:" + SceneManager.GetActiveScene().name;
		fps = 0;
	}

	private void Update()
	{
		fps++;
	}
}
