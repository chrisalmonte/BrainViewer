using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public Brain brain;
    public float
        camRotationSpeed = 400,
        distanceFromBrain = 5,
        zoomSpeed = 200,
        maxZoom = 3,
        minZoom = 6,
        adjustmentAnimationSpeed = 2;


    private bool
        isAdjustingView = false,
        controlsEnabled = true;

    private float normalizedAnimationTime = 0;
    private Vector3 brainPosition;
    private Quaternion 
        animationStart,
        animationEnd;
    

    // Start is called before the first frame update
    void Start()
    {
        brainPosition = brain.gameObject.transform.position;
        transform.LookAt(brainPosition);
        SetViewDistance(distanceFromBrain);
    }

    // Update is called once per frame
    void Update()
    {

        if (!isAdjustingView)
        {
            if (controlsEnabled)
            {
                if (Input.GetAxis("Mouse ScrollWheel") != 0)
                {
                    SetViewDistance(distanceFromBrain - (Input.GetAxis("Mouse ScrollWheel") * Time.deltaTime * zoomSpeed));
                }

                if (Input.GetMouseButton(1))
                {
                    transform.RotateAround(brainPosition, transform.up, camRotationSpeed * Time.deltaTime * Input.GetAxis("Mouse X"));
                    transform.RotateAround(brainPosition, -transform.right, camRotationSpeed * Time.deltaTime * Input.GetAxis("Mouse Y"));
                }

                if (Input.GetMouseButtonDown(0))
                    brain.ToggleLock();

            }
        }

        else AdjustView();
                
        
    }


    public void SetViewDistance(float newDistance)
    {
        if (newDistance > minZoom || newDistance < maxZoom)
            return;

        transform.Translate(Vector3.forward *-(newDistance - Vector3.Distance(transform.position, brainPosition)),Space.Self);
        distanceFromBrain = Vector3.Distance(transform.position, brainPosition);
    }


    public void TargetView(Vector3 normalizedAngle)
    {
        if (isAdjustingView)
            return;

        animationStart = Quaternion.LookRotation(transform.forward, transform.up);
        animationEnd = Quaternion.LookRotation(-normalizedAngle, Vector3.up);
        normalizedAnimationTime = 0;

        isAdjustingView = true;
    }

    private void AdjustView()
    {

        if (normalizedAnimationTime > 1)
        {
            transform.rotation = Quaternion.Lerp(animationStart, animationEnd, 1);
            isAdjustingView = false;
        }
                 
        
        else
        {
            transform.Translate(Vector3.forward * distanceFromBrain,Space.Self);
            transform.rotation = Quaternion.Lerp(animationStart, animationEnd, normalizedAnimationTime);
            transform.Translate(-Vector3.forward * distanceFromBrain,Space.Self);

            normalizedAnimationTime += Time.deltaTime * adjustmentAnimationSpeed;
        }
        
    }

    public void EnableControls(bool enable)
    {
        controlsEnabled = enable;
    }

}
