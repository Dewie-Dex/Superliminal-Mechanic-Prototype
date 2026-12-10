using UnityEngine;

public class Pickup : MonoBehaviour
{
    /* GAM102-1-2500973 Superliminal Mechanic
Copyright (C) 2025  Yan Tikhonova

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.*/

    LayerMask wallMask;
    LayerMask layerMask;
    GameObject heldObject;
    GameObject grabPoint;
    Rigidbody heldRb;
    Collider heldCollider;
    bool held;
    Vector3 originScale;
    Quaternion originRotation;
    Vector3 farPoint;
    float originDistance;
    float setDistance;
    float difference;
    MeshRenderer heldRenderer;
    Vector3 objectSize;
    private AudioSource heldSound;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Pickup");
        grabPoint = GameObject.Find("GrabPoint");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // pickup
        {
            // hold object when click
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask))
            {
                HoldObject(hit);
            }
            else
            {
            }
        }
        if (held == true)
        {
            farPoint = FarPoint();
            heldObject.transform.LookAt(transform.position);
            ScaleObject(heldObject, originScale, originDistance, setDistance);
            objectSize = heldRenderer.bounds.size;
            heldObject.transform.localPosition = FixCollision(objectSize, farPoint);
            ScaleObject(heldObject, originScale, originDistance, setDistance);

        }
        if (Input.GetMouseButtonUp(0) && held == true) // let go of object
        {
            DropObject();
        }
    }

    private Vector3 FarPoint() // get furthest point away
    {
        wallMask = LayerMask.GetMask("Wall");
        RaycastHit wallHit;
        Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out wallHit, Mathf.Infinity, wallMask);
        setDistance = wallHit.distance;
        return wallHit.point;
    }

    private float GetDifference(float Origin, float Set)
    {
        float difference;
        difference = Set / Origin;
        return difference;
    }

    private void HoldObject(RaycastHit hit)
    {
        held = true;
        heldObject = hit.transform.gameObject;
        heldRb = heldObject.GetComponent<Rigidbody>();
        heldRb.isKinematic = true; // stop gravity affecting object when held
        heldCollider = heldObject.GetComponent<Collider>();
        heldRenderer = heldObject.GetComponent<MeshRenderer>();
        heldSound = heldObject.GetComponent<AudioSource>();
        // move object to centre of camera
        heldObject.transform.position = grabPoint.transform.position;
        // store original scale and distance from player
        originRotation = heldObject.transform.localRotation;
        originScale = heldObject.transform.localScale;
        originDistance = hit.distance;
        heldSound.Play();
    }

    private void DropObject()
    {
        heldSound.Play();
        heldRb.isKinematic = false;
        heldRb = null;
        heldObject = null;
        heldCollider = null;
        heldSound = null;
        held = false;
    }

    private void ScaleObject(GameObject moveObject, Vector3 originScale, float originDistance, float farDistance)
    {
        difference = GetDifference(originDistance, farDistance);
        moveObject.transform.localScale = originScale * difference; // scale object proportional to distance moved
    }

    private Vector3 FixCollision(Vector3 objSize, Vector3 origin) // raycast in all directions
    {
        Vector3 newPosition = origin;
        RaycastHit hitUp;
        RaycastHit hitDown;
        RaycastHit hitForward;
        RaycastHit hitBack;
        RaycastHit hitRight;
        RaycastHit hitLeft;
        if (Physics.Raycast(origin - new Vector3(0.3f, 0.3f, 0.3f), Vector3.up, out hitUp, objSize[1], wallMask))
        {
            newPosition -= new Vector3(0, objSize[1] / 2, 0);
        }
        if (Physics.Raycast(origin + new Vector3(0.3f, 0.3f, 0.3f), Vector3.down, out hitDown, objSize[1], wallMask))
        {
            newPosition += new Vector3(0, objSize[1] / 2, 0);
        }
        if (Physics.Raycast(origin - new Vector3(0.3f, 0.3f, 0.3f), Vector3.right, out hitRight, objSize[0], wallMask))
        {
            newPosition -= new Vector3(objSize[0] / 2, 0, 0);
        }
        if (Physics.Raycast(origin + new Vector3(0.3f, 0.3f, 0.3f), Vector3.left, out hitLeft, objSize[0], wallMask))
        {
            newPosition += new Vector3(objSize[0] / 2, 0, 0);
        }
        if (Physics.Raycast(origin - new Vector3(0.3f, 0.3f, 0.3f), Vector3.forward, out hitForward, objSize[2] / 2, wallMask))
        {
            newPosition -= new Vector3(0, 0, objSize[2] / 2);
        }
        if (Physics.Raycast(origin + new Vector3(0.3f, 0.3f, 0.3f), Vector3.back, out hitBack, objSize[2] / 2, wallMask))
        { 
            newPosition += new Vector3(0, 0, objSize[2] / 2);
        }

        return newPosition;
    }
}
