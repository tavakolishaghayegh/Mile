using UnityEngine;

public class policemovment2 : MonoBehaviour
{
    
    [SerializeField] Transform pointC;
    [SerializeField] Transform pointD;
    [SerializeField] float speed=3f;
    Transform target;


    
    void Start()
    {
        target= pointD;
        
    }

    
    void Update()
    {
        transform.position=Vector2.MoveTowards(
            transform.position,target.position,speed*Time.deltaTime
        );
        if (Vector2.Distance(transform.position,target.position)<0.05f){
            if(target== pointC)
            {
                target=pointD;
            }
            else
            {
                target=pointC;
            }
            transform.Rotate(0, 0, 180);
            
        }
        
        
    }
}
