using System.Collections;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
public class TouchButton : XRBaseInteractable
{
    private TextMeshProUGUI numberText;
    private NumberPad numberPad;
    // Start is called before the first frame update
    private MeshRenderer buttonRenderer;
    private Material ogMat;
    public Material greeMat;
    private float pressCoolDown = 0.5f;
    private bool canPress = true;
    private void Awake()
    {
        numberText = GetComponentInChildren<TextMeshProUGUI>();
        numberPad = GetComponentInParent<NumberPad>();
        buttonRenderer = GetComponentInChildren<MeshRenderer>();
        ogMat = buttonRenderer.material;    


    }
    void Start()
    {
        
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        if(!canPress)
        {
            return;
        }
        string num = numberText.text.Trim();
        //call the methode in the number pad that stores the digits
        numberPad.TakePass(num);
        buttonRenderer.material = greeMat;
        StartCoroutine(PressCoolDown());

    }

    private IEnumerator PressCoolDown()
    {
        canPress = false;
        yield return new WaitForSeconds(pressCoolDown);
        canPress = true;
    }
    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        buttonRenderer.material = ogMat;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
