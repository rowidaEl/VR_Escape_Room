using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

using static UnityEngine.XR.Interaction.Toolkit.XRInteractionUpdateOrder;

public class CardReader : XRSocketInteractor
{
    private float initialPos;
    private float finalPos;
    private float minimumDis = 0.04f;
    private float distanceTravelled;
    private GameObject card;
    private Vector3 cardsUp;
    private bool cardOrientation = false;
    public GameObject TheLock;
    public bool isLocked = true;
   // public GameObject bar;


    private void Awake()
    {
        base.Awake();   

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        Debug.Log("Crad enterered Reader");
        initialPos = args.interactableObject.transform.position.y;
       // cardsUp = args.interactableObject.transform.up;
        card = args.interactable.gameObject;
    }
    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        finalPos = args.interactableObject.transform.position.y;
       
        distanceTravelled = initialPos - finalPos;


        Debug.Log("Card exited reader");
        Debug.Log("Initial Y: " + initialPos);
        Debug.Log("Final Y: " + finalPos);
        Debug.Log("Distance travelled: " + distanceTravelled);
        Debug.Log("Card orientation valid: " + cardOrientation);


        if (distanceTravelled > minimumDis && cardOrientation)
        {
            //remove the lock and bar on the door
            TheLock.SetActive(false);
            isLocked = false;
           // bar.SetActive(false);

        }
        card = null;
    }
    public override void ProcessInteractor(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractor(updatePhase);
      if(card != null)
        {
            float dotProduct = Vector3.Dot(card.transform.right, Vector3.up);
            Debug.Log("The dot product " + dotProduct);
            if (dotProduct >= 0.65f)
            {
                cardOrientation = true;

            }
            else
            {
                cardOrientation = false;
            }
        }


    }


    //so the card reader never selects whatever is in the socket (NO SNAPPING)
    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        return false;
    }
    // Update is called once per frame
    void Update()
    {
        
    }

}
