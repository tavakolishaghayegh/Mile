using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class delivery : MonoBehaviour
{
    bool hasPackage=false;
    int packageCount=0;

    
    [SerializeField]int totalpackage=7;
    [SerializeField] TMP_Text packagetext;
    [SerializeField] TMP_Text scoretext;

    void Start()
{
    totalpackage = GameObject.FindGameObjectsWithTag("package").Length;
}


    
     void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("package"))
        {
            packageCount++;
            hasPackage=true;
            Destroy(collision.gameObject);
            Debug.Log("package:"+ packageCount);
        }
        if (collision.CompareTag("deliverypoint"))
        {
            if(hasPackage && packageCount == totalpackage)
            {
                Debug.Log("oll done!");
                hasPackage=false;
                packageCount=0;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
            }
            else
            {
                Debug.Log("not done!");
            }
            
        }
              
    }
}
