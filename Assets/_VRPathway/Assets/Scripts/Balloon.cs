using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Balloon : MonoBehaviour
{
    private Rigidbody m_Rigidbody;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        //here we say the physics engine doesnt move the object 
        //bec we will be moving it via code 
        //balloon is initially frozen
        m_Rigidbody.isKinematic = true;
        m_Rigidbody.useGravity = false;
    }

    public void Detach()
    {
        //to remove the parent so we could remove it
        transform.SetParent(null);
        //so we could affect it with gravity
        m_Rigidbody.isKinematic = false;

        //this applies continious force every frame
        var force = gameObject.AddComponent<ConstantForce>();
        //that constant force is in the up direction 
        force.force = Vector3.up;
    }
    
}
