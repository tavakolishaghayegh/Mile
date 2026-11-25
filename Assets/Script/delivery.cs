using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class delivery : MonoBehaviour
{
    bool hasPackage=false;
    

    
    [SerializeField]int totalpackage=7;
    [SerializeField] TMP_Text packagetext;
    [SerializeField] TMP_Text scoretext;
    int packageCount=0;
    int score=0;

    void Start()
{
    totalpackage = GameObject.FindGameObjectsWithTag("package").Length;
     UpdateScoreText();
     UpdatePackageText();
}
    void UpdatePackageText()
    {
        packagetext.text = "Packages: " + packageCount + "/" + totalpackage;
        
    }
    public void reducescore(int amount)
    {
        score-=amount;
        UpdateScoreText(); 

    }
    void UpdateScoreText()
    {
        scoretext.text = "Score: " + score;

        
    }


    
     void OnTriggerEnter2D(Collider2D collision) {
        if(collision.CompareTag("package"))
        {
            packageCount++;
            score+=100;
            hasPackage=true;
            Destroy(collision.gameObject);
            Debug.Log("package:"+ packageCount);
            UpdateScoreText();
            UpdatePackageText();
        }
        if (collision.CompareTag("deliverypoint"))
        {
            if(hasPackage && packageCount == totalpackage)
            {
                Debug.Log("oll done!");
                hasPackage=false;
                packageCount=0;
                score-=50;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
                
            }
            else
            {
                Debug.Log("not done!");
            }
             UpdatePackageText();
            
        }
              
    }

}
