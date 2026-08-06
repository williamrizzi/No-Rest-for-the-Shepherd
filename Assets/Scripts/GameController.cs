using UnityEngine;

public class GameController : MonoBehaviour
{
    [Header("References")]
    private MapGenerator mapGen;
    private CameraSmooth cam;

    public GameObject gameTitle;
    public GameObject playButton;

    [Header("Player")]
    public Vector2 playerSpawnPoint;
    public GameObject playerObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mapGen = GetComponent<MapGenerator>();

        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraSmooth>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            MainMenuUI(true);
        }
    }

    public void PlayButton()
    {
        MainMenuUI(false);

        mapGen.GenerateMap();

        GameObject obj = Instantiate(playerObject, playerSpawnPoint, Quaternion.identity);
        obj.GetComponentInChildren<AnimController>().state = AnimController.animState.idle;

        cam.player = obj;
    }
      

    private void MainMenuUI(bool state)
    {
        gameTitle.SetActive(state);
        playButton.SetActive(state);

    }
}
