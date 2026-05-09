using System.Collections;
using System.Collections.Generic;

using TMPro;

using UnityEngine;

public class TheDisplay : MonoBehaviour
{
    private TextMeshProUGUI OgScreen;
    private string ogText = "";
    // Start is called before the first frame update
    private void Awake()
    {
        OgScreen = GetComponentInChildren<TextMeshProUGUI>();
        ogText = OgScreen.text;
    }

    public void ResetDisplay()
    {
        OgScreen.text = ogText;
    }
    public void DisplayPass(string pass)
    {
        OgScreen.text = pass;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
