using UnityEngine;

public class policemovment : MonoBehaviour
{
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    [SerializeField] float speed=5f;
    Transform target;


    
    void Start()
    {
        target= pointB;
        
    }

    
    void Update()
    {
        transform.position=Vector2.MoveTowards(
            transform.position,target.position,speed*Time.deltaTime
        );
        if (Vector2.Distance(transform.position,target.position)<0.05f){
            if(target== pointA)
            {
                target=pointB;
            }
            else
            {
                target=pointA;
            }
            
        }
        
    }
}
