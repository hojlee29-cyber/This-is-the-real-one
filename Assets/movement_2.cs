using UnityEngine;

public class movement_2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D archer;
    public Sprite ArcherStanding;
    public Sprite ArcherRunning1;
    public Sprite ArcherRunning2;
    public Sprite ArcherJump;
    private SpriteRenderer Sprite;
    void Start()
    {
        Sprite = GetComponent<SpriteRenderer>();
        Sprite.sprite = ArcherStanding;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 verticalMovement = new Vector3(0, 10, 0);
        
        if (Input.GetKeyDown(KeyCode.UpArrow) == true)
        {
            archer.linearVelocity = verticalMovement;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) == true)
        {
            archer.linearVelocity = verticalMovement * (-1);
        }
        
        Vector3 horizontalMovement = new Vector3(0, 5, 0);
        
        if (Input.GetKey(KeyCode.RightArrow) == true)
        {
            archer.linearVelocity = horizontalMovement;
        }
        
        if (Input.GetKey(KeyCode.LeftArrow) == true)
        {
            archer.linearVelocity = horizontalMovement * (-1);
        }
    }
}
