using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;

/*
The interactor gives you
RayCast
grabbing
velocity
position
 */

//////////////

/*
 The controller gives you
haptics
button 
trigger
 */

public class BallonInflator : XRGrabInteractable
{
    [Header("Ballon Data")]
    public Transform attachPoint;
    public Balloon balloonPrefab;
    private Balloon m_BalloonInstance;
    //to store the VR controller that grabbed the object
    private XRBaseController m_Controller;
    private XRBaseControllerInteractor controllerInteractor;
    private Vector3 previousPosition;
    /*
    private float currentTriggervalue = 0.0f;
    private float hapticMultiplier = 0.8f;
    private float hapticDuration = 0.05f;
    */


    // Start is called before the first frame update
    void Start()
    {
        
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        m_BalloonInstance = Instantiate(balloonPrefab, attachPoint);

        //this stores the object that grabbed this interactable
        // interactorObject can be : XR direct interactor / ray interactor/ socket interactor
        //here we extract the object that grabbed this interactable then
        //try to cast it as of Type XRBaseControllerInteractor which is the base class that all interactors inheret from
        //we say treat the interactor object as a controller as the controllers are the ones that has the functions and the data we want to access
        //think of it like a float type variable for example 
        //it will have something like leftHand DirectInteractor for example
          controllerInteractor = args.interactorObject as XRBaseControllerInteractor ;


        //here we extract the actuall controller
        //now we get the controller that is driving the interactor
        //for example the Left Hand controller
        m_Controller = controllerInteractor.xrController;

        previousPosition  = controllerInteractor.xrController.transform.position;


        //takes amplitude,duration
        //amplitude can be from 0 to 1 
        m_Controller.SendHapticImpulse(1, 0.5f);

        Debug.Log(m_Controller);
    }
    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        Destroy(m_BalloonInstance.gameObject);
    }

    //gets called everey frame to process the interactables registered to this manager
    //The XR Interaction Manager automatically calls ProcessInteractable() for every interactable object each frame to update VR interactions
    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        //isSelected is an inhereted variable from the XR grab interactable
        if (isSelected && m_Controller != null && m_BalloonInstance != null)
          {
            // Vector3.one is (1,1,1)
            //in math.lerp(the lower threshold,higher threshold,the percentage btween them from [0-1])
            //here we want it to be the trigger value depenending on how hard the trigger is being presssed
            //since we are sing the trigger to make the ballon bigger we will look into
            //activateInteractionState.value which is already a number betee 0 and 1 according how hard the trigger is pressed (aka the trigger value)
            //MAINLY THIS --> Mathf.Lerp(1,4,triggerValue)
            m_BalloonInstance.transform.localScale = Vector3.one * Mathf.Lerp(1.0f, 4.0f,m_Controller.activateInteractionState.value);
            m_Controller.SendHapticImpulse(m_Controller.activateInteractionState.value, 0.05f);

            Vector3 currentPosition = controllerInteractor.xrController.transform.position;
            float velocity = (currentPosition - previousPosition).magnitude / Time.deltaTime;
            previousPosition = currentPosition;

            // float velocity = controllerInteractor.attachTransform.GetComponent<Rigidbody>().velocity.magnitude;
           
            if(velocity > 3.0f) 
            {
            m_BalloonInstance.Detach();
             m_BalloonInstance = null;

            }


        }
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
