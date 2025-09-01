using UnityEngine;

public class SplitScreenManager : MonoBehaviour
{
    public Camera[] playerCameras;
    public int playerCount = 2;

    void Start()
    {
        SetupSplitScreen();
    }

    void SetupSplitScreen()
    {
        if (playerCount == 2)
        {
            // Horizontal split for 2 players
            playerCameras[0].rect = new Rect(0, 0.5f, 1, 0.5f);
            playerCameras[1].rect = new Rect(0, 0, 1, 0.5f);
        }
        else if (playerCount == 3)
        {
            // 2 top, 1 bottom
            playerCameras[0].rect = new Rect(0, 0.5f, 0.5f, 0.5f);
            playerCameras[1].rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
            playerCameras[2].rect = new Rect(0, 0, 1, 0.5f);
        }
        else if (playerCount == 4)
        {
            // Grid 2x2
            playerCameras[0].rect = new Rect(0, 0.5f, 0.5f, 0.5f);
            playerCameras[1].rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
            playerCameras[2].rect = new Rect(0, 0, 0.5f, 0.5f);
            playerCameras[3].rect = new Rect(0.5f, 0, 0.5f, 0.5f);
        }
    }
}
