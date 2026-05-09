using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using UnityEngine;

public class NumberPad : MonoBehaviour
{
    private string correctPass = "1442";
    private string passEntered = "";
    public GameObject cardSpawnPoint;
    public GameObject cardPrefab;
    private bool flag = false; // for resetting entered pass when wrong
    public TheDisplay myScreen;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    /*
      public void TakePass(string pass)
     { int count = correctPass.Length;
          string completePass = "";
         if(count == 0 && flag == false)
         {
             ComparePass(completePass);
         }
         else if(count > 0 && flag == false)
         {
             completePass += pass;
             count = count -1;
         }
         else if (flag == true)
         {
             completePass = "";
             return;
         }

     }
     */

    public void TakePass(string pass)
    {
        if (flag)
            return;
        passEntered += pass;
        Debug.Log("passEntered is now: " + passEntered + " LENGTH: " + passEntered.Length);
        Debug.Log("correctPass length: " + correctPass.Length);
        Debug.Log("passEntered is now: " + passEntered);
        myScreen.DisplayPass(passEntered);
        if(passEntered.Length == correctPass.Length)
        {
            Debug.Log("LAUNCHING COMPAREPASS");
            flag = true;
            StartCoroutine(ComparePass(passEntered));
        }

    }


    //we used a coroutine bec we want the screen to stop for 3 second before displaying the original text again 
    // but still hace the rest of the game running just pause the screen only for 3 seconds
    private IEnumerator ComparePass(string passIn)
    {
       // flag = true;
        if (passIn == correctPass)
        {
            Debug.Log("Comparing: " + passIn + " vs " + correctPass);
            Instantiate(cardPrefab, cardSpawnPoint.transform.position, cardSpawnPoint.transform.rotation);
            Debug.Log("Card spawned");
            // passEntered = "";
            yield return new WaitForSeconds(2f);
            myScreen.ResetDisplay();


        }
        else
        {
            //flag = true;
            yield return new WaitForSeconds(3f);         
            myScreen.ResetDisplay();
        }
        flag = false;
        passEntered = "";
    }


    /*
     private IEnumerator ComparePass(string passIn)
    {
        string passTillNow = "";
        for(int i = 0; i < correctPass.Length;i++)
        {
            if (passIn[i] != correctPass[i])
            {
                //make the origiinal text on the display go back to what it was
                //maybe we can call a methode called reset text in the display script
                // make a delay of several seconds so that the user can get feedback                
                flag = true;
                myScreen.ResetDisplay();
                //return false;
            }
            else
            {
                passTillNow += passIn[i];
                myScreen.DisplayPass(passTillNow);
                continue;
            }
            
        }
        Instantiate(cardPrefab, cardSpawnPoint.position, cardSpawnPoint.rotation);

       // return true;
    }
     */




    // Update is called once per frame
    void Update()
    {
        
    }
}
