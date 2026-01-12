using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Camera mainCamera;
    public Vector3 offset = new Vector3(0, 2f, 0);
    
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        transform.localPosition = offset;
    }
    
    void LateUpdate()
    {
        if (mainCamera != null)
        {
            // Perfect flat alignment with camera
            // transform.rotation = mainCamera.transform.rotation;
            
            transform.rotation = Quaternion.LookRotation(
                transform.position - mainCamera.transform.position,
                mainCamera.transform.up
            );
            
            transform.localPosition = offset;
            
            // Keep position relative to parent
            transform.localPosition = offset;
        }
    }
}
