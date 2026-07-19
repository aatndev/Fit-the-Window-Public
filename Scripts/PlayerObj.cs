using UnityEngine;

public class PlayerObj : MonoBehaviour
{
    private GameManager gameManager;
    void Awake()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.transform.CompareTag("hit"))
        {
            Debug.Log("Hit");
            gameManager.Menu();
        }
        else if(other.transform.CompareTag("thru"))
        {
            Debug.Log("Passed");
            gameManager.Pass();
        }

        //recreation
        int ind = gameManager.positions.Length-1;
        Transform lastPassObj = gameManager.positions[ind].GetChild(0).Find("pass");
        if (other.transform == lastPassObj)
        {
            Debug.Log("Recreated");
            gameManager.RecreateObstacles();
        }
    }
}
