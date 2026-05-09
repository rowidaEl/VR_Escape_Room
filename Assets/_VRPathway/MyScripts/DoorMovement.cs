using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

using static UnityEngine.XR.Interaction.Toolkit.XRInteractionUpdateOrder;

public class DoorMovement : XRBaseInteractable  
{
    private Vector3 localDragDirection = new Vector3 (-1 ,0,0);
    private Vector3 m_WorldGlobalDrag;
    public GameObject door;
    public CardReader cardReader; //to check for the boolean isLocked
    private Transform initalHandPos;
    private Vector3 pullVector;
    private Transform doorHandle;
    //private Rigidbody doorrb;
    private Transform doorTransform;
    private Vector3 doorInitialPos;
    private Vector3 doorFinalPos;
    private float dragDistance = 0.8f;
    public int doorWeight = 20;









    /*
     ProcessInteractable → runs on things being interacted with (your door handle — the thing being grabbed)
    ProcessInteractor → runs on things doing the interacting (the controller/hand — the thing grabbing)
     */

    // Start is called before the first frame update
    void Start()
    {

        m_WorldGlobalDrag = transform.TransformDirection(localDragDirection).normalized;
        doorHandle = GetComponent<Transform>();
       // doorrb = door.GetComponent<Rigidbody>();
        doorTransform = door.GetComponent<Transform>();
        doorInitialPos = doorTransform.position;
        doorFinalPos = doorInitialPos + (m_WorldGlobalDrag * dragDistance);
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);  
       
       

        /*
         isSelected is a built-in XRI boolean that means:
        "Is someone currently grabbing this interactable right now?"
         */
        if (cardReader.isLocked == false && isSelected)
        {
            initalHandPos =  firstInteractorSelecting.GetAttachTransform(this).transform;
            pullVector = initalHandPos.position - doorHandle.position;
           
            float dotProduct = Vector3.Dot(pullVector,m_WorldGlobalDrag);
            float speed = (Mathf.Abs(dotProduct)/doorWeight)*Time.deltaTime;
            if (dotProduct > 0)
            {
                door.transform.position = Vector3.MoveTowards(door.transform.position, doorFinalPos, speed);

              
            }
            else
            {
                door.transform.position = Vector3.MoveTowards(door.transform.position, doorInitialPos, speed);
                
            }

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
