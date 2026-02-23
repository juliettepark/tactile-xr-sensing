using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    void LateUpdate()
    {
        // Makes the object rotate to face the camera every frame
        transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                         Camera.main.transform.rotation * Vector3.up);
    }
}