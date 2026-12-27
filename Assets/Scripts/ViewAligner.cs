using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewAligner : MonoBehaviour
{
    public CameraControl controller;
    public Vector3 newNormalizedView;


    public void SendViewToCamera()
    {
        controller.TargetView(newNormalizedView);
    }

    public void ResetCameraRotation()
    {
        controller.TargetView(controller.gameObject.transform.position.normalized);
    }
}
