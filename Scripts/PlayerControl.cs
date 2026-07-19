using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [Header("Camera Vars")]
    private Transform playerCam;
    public float dur;
    private float timer;
    private float progress;
    public int startI = 0;
    public int endI = 1;

    [Header("Scrolling")]
    public float scrollSen = 0.5f;
    public float minScale = 0.5f;
    public float maxScale = 5f;

    //scripts
    private GameManager gameManager;
    void Awake()
    {
        playerCam = transform.Find("Cam");
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        //IsGameOn
        if (gameManager.isPlaying)
        {
            Timer();
            Movement();

            //input
            Input();
        }
        else
        {
            startI = 0;
            endI = 1;
            timer = 0;
            progress = 0;
        }
    }

    //Input
    private void Input()
    {
        //moving
        Vector2 cursorPos = Mouse.current.position.ReadValue();

        cursorPos.x = Mathf.Clamp(cursorPos.x, 0, Screen.width);
        cursorPos.y = Mathf.Clamp(cursorPos.y, 0, Screen.height);

        Vector3 cursorPos3d = new Vector3(cursorPos.x, cursorPos.y, 6);
        Vector3 worldPos = playerCam.GetComponent<Camera>().ScreenToWorldPoint(cursorPos3d);

        Vector3 pos = gameManager.playerObj.transform.position;
        pos.x = worldPos.x;
        pos.y = worldPos.y;
        gameManager.playerObj.transform.position = pos;

        //scrolling
        Vector2 scroll = Mouse.current.scroll.ReadValue();

        if(scroll.y != 0)
        {
            Debug.Log(scroll.y);
            Vector3 scale = gameManager.playerObj.transform.localScale;

            float scaleAmt = scroll.y * scrollSen;

            scale.x += scaleAmt;
            scale.y += scaleAmt;

            scale.x = Mathf.Clamp(scale.x, minScale, maxScale);
            scale.y = Mathf.Clamp(scale.y, minScale, maxScale);

            Debug.Log(scale);

            gameManager.playerObj.transform.localScale = scale;
        }
    }

    //Movement
    private void Timer()
    {
        timer += Time.deltaTime;
        progress = Mathf.Clamp01(timer/dur);
    }
    private void Movement()
    {
        transform.position = Vector3.Lerp(gameManager.positions[startI].position, gameManager.positions[endI].position, progress);
        transform.rotation = Quaternion.Slerp(gameManager.positions[startI].rotation, gameManager.positions[endI].rotation, progress);

        if(progress >= 1)
        {
            ChangePosI();
        }
    }
    private void ChangePosI()
    {
        timer = 0;
        if(endI == gameManager.positions.Length - 1)
        {
            startI = 0;
            endI = 1;
            return;
        }
        startI++;
        endI++;
    }
}
