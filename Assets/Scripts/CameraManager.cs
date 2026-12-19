using JetBrains.Annotations;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Camera mainCamera; // Reference to the main camera
    public Camera secondCamera;
    public KeyCode switchKey = KeyCode.C;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera.enabled = true;
        secondCamera.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(switchKey))
        {
            mainCamera.enabled = !mainCamera.enabled;
            secondCamera.enabled = !secondCamera.enabled;

        }
    }
}
