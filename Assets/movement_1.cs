using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class movement : MonoBehaviour
{
    public Rigidbody2D tanky;
    public Sprite TankyStanding;
    public Sprite TankyMovement1;
    public Sprite TankyMovement2;
    public Sprite TankyJump;
    private SpriteRenderer Sprite;
    bool right = false;
    float walkTime = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        Sprite = GetComponent<SpriteRenderer>();
        Sprite.sprite = TankyStanding; //start regular
    }

    // Update is called once per frame
    void Update() {
        Vector3 verticalMovement = new Vector3(0, 10, 0); //vertical velocity
        
        if (Input.GetKeyDown(KeyCode.UpArrow)) { //moving up
            tanky.linearVelocity = verticalMovement;
            if (tanky.linearVelocity.y != 0f) { //if sprite is moving
                Sprite.sprite = TankyJump;
            }
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow)) { //moving down
            tanky.linearVelocity = verticalMovement * (-1);
        }
        else { //regular position
            Sprite.sprite = TankyStanding;
        }
        
        Vector3 horizontalMovement = new Vector3(0, 5, 0); //horizontal velocity
        
        if (Input.GetKey(KeyCode.RightArrow) == true) { //moving right
            transform.position += horizontalMovement * Time.deltaTime;
            if (walkTime == 0.5f) {
                if (Sprite.sprite == TankyMovement1) {
                    Sprite.sprite = TankyMovement2;
                }
                else {
                    Sprite.sprite = TankyMovement1;
                }
            }
            if (right == false) {
                Sprite.flipX = true;
            }
            right = true;
            walkTime += Time.deltaTime; //walking time tracker for animation
        }
        
        else if (Input.GetKey(KeyCode.LeftArrow) == true) { //moving left
            tanky.linearVelocity = horizontalMovement * (-1);
            if (walkTime == 0.5f) {
                if (Sprite.sprite == TankyMovement1) {
                    Sprite.sprite = TankyMovement2;
                }
                else {
                    Sprite.sprite = TankyMovement1;
                }
            }
            if (right == true) {
                Sprite.flipX = false;
            }
            right = false;
            walkTime += Time.deltaTime; //walking time tracker for animation
        }

        else { //regular position
            Sprite.sprite = TankyStanding;
        }
    }
}
