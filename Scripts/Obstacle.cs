using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Generating Hole and Wall")]
    private Transform top;
    private Transform bottom;
    private Transform left;
    private Transform right;

    private float wallWidth = 13;
    private float wallHeight = 7;

    private float minHoleSize = 1.5f;
    private float maxHoleSize = 7;

    [Header("Texture Material")]
    public Material[] topDownMaterials;
    public Material[] leftRightMaterials;

    void Awake()
    {
        top = transform.Find("top");
        bottom = transform.Find("bottom");
        left = transform.Find("left");
        right = transform.Find("right");
    }
    
    void Start()
    {
        GenerateHole();
        RandomAsset();
    }

    private void RandomAsset()
    {
        int i = Random.Range(0, topDownMaterials.Length);

        top.GetComponent<MeshRenderer>().material = topDownMaterials[i];
        bottom.GetComponent<MeshRenderer>().material = topDownMaterials[i];
        left.GetComponent<MeshRenderer>().material = leftRightMaterials[i];
        right.GetComponent<MeshRenderer>().material = leftRightMaterials[i];
    }

    public void GenerateHole()
    {
        float holeSize = Random.Range(minHoleSize, maxHoleSize);

        float holeXPos = Random.Range(
            -wallWidth/2 + holeSize/2,
            wallWidth/2 - holeSize/2
        );

        float holeYPos = Random.Range(
            -wallHeight/2 + holeSize/2,
            wallHeight/2 - holeSize/2
        );

        //top
        float topHeight = wallHeight /2 - (holeYPos + holeSize / 2);
        top.localScale = new Vector3(wallWidth, topHeight, top.localScale.z);
        top.localPosition = new Vector3(0, holeYPos + holeSize / 2 + topHeight / 2, 0);

        //bottom
        float bottomHeight = holeYPos - holeSize / 2 + wallHeight / 2;
        bottom.localScale = new Vector3(wallWidth, bottomHeight, bottom.localScale.z);
        bottom.localPosition = new Vector3(0, -wallHeight / 2 + bottomHeight / 2, 0);

        //left
        float leftWidth = holeXPos - holeSize/2 + wallWidth / 2;
        left.localScale = new Vector3(leftWidth, holeSize, left.localScale.z);
        left.localPosition = new Vector3(-wallWidth / 2 + leftWidth / 2, holeYPos, 0);

        //right
        float rightWidth = wallWidth / 2 - (holeXPos + holeSize / 2);
        right.localScale = new Vector3(rightWidth, holeSize, right.localScale.z);
        right.localPosition = new Vector3(holeXPos + holeSize / 2 + rightWidth / 2, holeYPos, 0);
    }
}
