using UnityEngine;
using System.Collections;
using UnityEditor;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text SpeedNum;
    public int SpeedCount;
    public Text BalanceNum;
    public int BalanceCount;
    public Slider StaminaBar;
    public float sliderTime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StaminaBar.value = 0;
    }

   

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButtonDown(0)) 
        {
            StaminaBar.value +=5;
            Debug.Log("Clicked");
        }

        if (StaminaBar.value >= 100) 
        {
            SpeedCount++;
            BalanceCount++;
            SpeedNum.text = SpeedCount.ToString();
            BalanceNum.text = BalanceCount.ToString();
            StaminaBar.value -=99;
        }
        
    }
}
