using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using  System.Collections;

public class car : MonoBehaviour
{
    [SerializeField]float CurrentSpeed = 6f;
    [SerializeField]float steerSpeed = 200f;
    [SerializeField] float boostSpeed =10f;
    [SerializeField] float regularSpeed=5f;
     [SerializeField] float movespeed=5f;
     bool isAlive=true;
     int hitCount=0;
     delivery mydelivery;
    Rigidbody2D myRigidbody;
    BoxCollider2D  myBoxCollider;
    Health myHealth;
    ParticleSystem carfire;
    AudioSource ExplosionSound;
        void Start()
    { 
        myRigidbody=GetComponent<Rigidbody2D>();
        myBoxCollider=GetComponent<BoxCollider2D>();
        mydelivery=GetComponent<delivery>();
        myHealth=GetComponent<Health>();
        myHealth = FindAnyObjectByType<Health>();
        myHealth.UpdateHearts(3);
        carfire=GetComponentInChildren<ParticleSystem>();
        ExplosionSound=GetComponent<AudioSource>();
        
    }

   
    void Update()
    {
        Move();
        
        
        
        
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
    void OnCollisionEnter2D(Collision2D collision) { int barrierLayer = LayerMask.GetMask("Barriers", "police");
if (isAlive && (barrierLayer & (1 << collision.gameObject.layer)) != 0)
{
    hitCount++;

    mydelivery.reducescore(50);
    myHealth.UpdateHearts(3-hitCount);

    if (hitCount >= 3)
    {
        isAlive = false;
        carfire.Play();
        StartCoroutine(DestroyCar());
        ExplosionSound.Play();

       
    }
}
}
 IEnumerator DestroyCar()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
       
    }
    
        
   

}
