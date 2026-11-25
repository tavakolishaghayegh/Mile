using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class car : MonoBehaviour
{
    [SerializeField]float CurrentSpeed = 6f;
    [SerializeField]float steerSpeed = 200f;
    [SerializeField] float boostSpeed =10f;
    [SerializeField] float regularSpeed=5f;
     [SerializeField] float movespeed=5f;
     bool isAlive=true;
    Rigidbody2D myRigidbody;
    BoxCollider2D  myBoxCollider;
        void Start()
    { 
        myRigidbody=GetComponent<Rigidbody2D>();
        myBoxCollider=GetComponent<BoxCollider2D>();
        
    }

   
    void Update()
    {
        Move();
        Die();
        
        
        
    }
    
    
    void Move()
    {
       
        Vector2 movement = Vector2.zero;

if (Keyboard.current.upArrowKey.isPressed)
    movement.y = 1;

if (Keyboard.current.downArrowKey.isPressed)
    movement.y = -1;

if (Keyboard.current.rightArrowKey.isPressed)
    movement.x = 1;

if (Keyboard.current.leftArrowKey.isPressed)
    movement.x = -1;
        

        
        myRigidbody.linearVelocity=transform.up * movement.y * movespeed;
        if (movement.y != 0)

    {

        float rotation = -movement.x * steerSpeed * Time.deltaTime* movement.y;
        myRigidbody.MoveRotation(myRigidbody.rotation+ rotation);

    

    }



        
    }
    void Die()
    {
        if ( isAlive && myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Barriers", "police")))
        {
            isAlive=false;
            Destroy(gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }

}
