using UnityEngine;
using   UnityEngine.UI; 


public class Health : MonoBehaviour
{
    [SerializeField] Image[] hearts;
    public void UpdateHearts(int currentHealth)
    { for(int i =0; i < hearts.Length; i++)
        {
            if(i< currentHealth)
            {
                hearts[i].color=Color.red;
            }
            else
            {
                hearts[i].color=Color.gray;
            }
        }
        
    }
}
