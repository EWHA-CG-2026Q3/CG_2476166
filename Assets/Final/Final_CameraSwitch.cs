using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class Final_CameraSwitch : MonoBehaviour
{
    public GameObject playerCamera;
    public GameObject tourCamera;

    void Start()
    {
        tourCamera.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.cKey.wasPressedThisFrame) return;

        bool tour = !tourCamera.activeSelf;
        tourCamera.SetActive(tour);
        playerCamera.SetActive(!tour);

        if (tour)
        {
            var anim = tourCamera.GetComponent<SplineAnimate>();
            if (anim != null) anim.Restart(true);
        }
    }
}