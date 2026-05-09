using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using System.Security.Cryptography;
public class Scanner : XRGrabInteractable
{
    [Header("Scanner Data")]
    public Animator animator;
    public LineRenderer laserRenderer;
    private Material originalMaterial;
    public Material hovermaterial;
    private MeshRenderer meshRenderer;
    private Material hoveredOGMaterial;
    private MeshRenderer currentTargetRenderer;


    public TextMeshProUGUI targetName;
    public TextMeshProUGUI targetPosition;
    // Start is called before the first frame update

    protected override void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        originalMaterial = meshRenderer.material;
        base.Awake();
        ScannerActivated(false);
    }
    void Start()
    {
       
       

    }
    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        meshRenderer.material = hovermaterial;
    }
    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        meshRenderer.material = originalMaterial;
    }
    protected override void OnActivated(ActivateEventArgs args)
    {
      base.OnActivated(args);
        ScannerActivated(true);
        //ScanForObjects();

    }

    protected override void OnDeactivated(DeactivateEventArgs args)
    {
        base.OnDeactivated(args);
        ScannerActivated(false);

    }



    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        //always youy have to call the base function to make the original function then do whatever functionality you override
        base.OnSelectEntered(args);
        animator.SetBool("Opened", true);
        targetName.SetText("Ready to scan!!");
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
       base.OnSelectExited(args);
        animator.SetBool("Opened", false);
    }

    private void ScannerActivated(bool isActivated)
    {
        laserRenderer.gameObject.SetActive(isActivated);
        targetName.gameObject.SetActive(isActivated);
        targetPosition.gameObject.SetActive(isActivated);
    }

    private void ScanForObjects()
    {
        //this provides data about the object the raycast hit
        RaycastHit hit;

        Vector3 worldHit = laserRenderer.transform.position + laserRenderer.transform.forward * 1000.0f;

        //Physics.Raycast(
        //origin as in origin position the ray will shoot from
        //dircetion as in the direction it will go to
        if (Physics.Raycast(laserRenderer.transform.position, laserRenderer.transform.forward, out hit))
        {

            MeshRenderer newRenderer = hit.collider.GetComponent<MeshRenderer>();
           // hoveredOGMaterial = newRenderer.material;
            if (newRenderer != null)
            {
                //did we move to a new object
                if(currentTargetRenderer != newRenderer)
                {
                    //my current target is not nothing so i save its material before changeing
                   if(currentTargetRenderer != null)
                    {
                        currentTargetRenderer.material = hoveredOGMaterial;
                    }
                   currentTargetRenderer = newRenderer;
                    hoveredOGMaterial = currentTargetRenderer.material;
                    currentTargetRenderer.material = hovermaterial;

                }
                
            }


           
            worldHit = hit.point;
           // Vector3 size = hit.collider.bounds.size;
            targetName.SetText(hit.collider.name) ;
            targetPosition.SetText(hit.transform.position.ToString());
          
        }
        else
        {
            targetName.SetText("Ready to Scan!!");
            targetPosition.SetText("");
           
        }
        // first the laserRenderer has start point -> 0 and endpoint -> 1  (which is the one we are setting)
        // InverseTransformPoint to change from local to world position 
        laserRenderer.SetPosition(1, laserRenderer.transform.InverseTransformPoint(worldHit));
    }

    //gets called each frame to process all the interactors registered to this manager
    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        if (laserRenderer.gameObject.activeSelf)
            ScanForObjects();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
