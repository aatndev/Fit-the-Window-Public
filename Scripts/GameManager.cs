using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Obstacles")]
    public Transform[] positions;
    public Transform[] positionEL;

    [SerializeField] private GameObject obstacle;

    [Header("Mechanics")]
    public bool isPlaying;
    private float score;
    private float highScore;
    private bool newHS = false;

    private float maxPoints = 40;
    private float minPoints = 0;
    
    private float durInPerPass = 0.05f;

    [Header("UI")]
    public GameObject menuPage;
    public GameObject playPage;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Player Object")]
    public GameObject playerObj;

    [Header("Audio")]
    public AudioSource AS;
    public AudioClip selectAC;
    public AudioClip highscoreAC;
    public AudioClip scoreAC;
    public AudioClip newAC;
    public AudioClip deathAC;
    
    [Header("Skybox")]
    [SerializeField] private Material[] skyboxes;
    private int skyboxI = 0;

    //scripts
    PlayerControl playerControl;

    void Awake()
    {
        playerControl = GameObject.Find("Player").GetComponent<PlayerControl>();
        for(int i = 1; i<positions.Length; i++)
        {
            Instantiate(obstacle, positions[i].position, transform.rotation, positions[i]);
        }
    }
    void Start()
    {
        int ind = positions.Length-1;

        positionEL = new Transform[ind];

        for(int i=0; i < ind; i++)
        {
            positionEL[i] = positions[i];
        }

        scoreText.text = "Score: " + score;
        highScoreText.text = "Best: " + highScore;

        Play();
    }

    public void Pass()
    {
        //score
        float currentScale = playerObj.transform.localScale.x;
        float slope = (maxPoints - minPoints) / (playerControl.maxScale - playerControl.minScale);
        float incSc = minPoints + ((currentScale - playerControl.minScale) * slope);

        score += incSc;
        scoreText.text = "Score: " + score.ToString("0.##");

        if(highScore < score)
        {
            highScore = score;
            newHS = true;
        }
        else
        {
            newHS = false;
        }

        //duration
        playerControl.dur -= durInPerPass;

        //sound
        if(incSc > 15)
            AS.PlayOneShot(highscoreAC);
        else
            AS.PlayOneShot(scoreAC);
    }

    public void Menu()
    {
        Cursor.visible = true;

        if (newHS)
        {
            AS.PlayOneShot(newAC);
            highScoreText.text = "Best: " + highScore.ToString("0.##") + " [NEW]";
        }
        else
        {
            AS.PlayOneShot(deathAC);
            highScoreText.text = "Best: " + highScore.ToString("0.##");
        }

        playPage.SetActive(false);
        isPlaying = false;
        playerObj.SetActive(false);

        menuPage.SetActive(true);

        playerControl.dur = 2.5f;
    }
    public void Play()
    {
        RecreateObstacles();
        score = 0;

        AS.PlayOneShot(selectAC);

        Cursor.visible = false;

        StartCoroutine(PlayPage());
        isPlaying = true;
        playerObj.SetActive(true);

        menuPage.SetActive(false);
    }
    IEnumerator PlayPage()
    {
        playPage.SetActive(true);
        yield return new WaitForSeconds(3);
        playPage.SetActive(false);
    }

    public void RecreateObstacles()
    {
        for(int i=1; i<positionEL.Length; i++)
        {
            GameObject obstacleToRemove = positionEL[i].GetChild(0).gameObject;
            Destroy(obstacleToRemove);
            Instantiate(obstacle, positionEL[i].position, transform.rotation, positionEL[i]);
        }
    }

    public void NextSkybox()
    {
        skyboxI++;
        if(skyboxI >= skyboxes.Length)
        {
            skyboxI = 0;
        }
        RenderSettings.skybox = skyboxes[skyboxI];
    }
    public void PrevSkybox()
    {
        skyboxI--;
        if(skyboxI < 0)
        {
            skyboxI = skyboxes.Length - 1;
        }
        RenderSettings.skybox = skyboxes[skyboxI];
    }
}
