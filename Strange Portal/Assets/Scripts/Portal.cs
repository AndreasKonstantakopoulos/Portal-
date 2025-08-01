using UnityEngine;

public class Portal : MonoBehaviour
{
    public Transform playerCamera;
    public Transform portalA;
    public Transform portalB;
    public Camera portalCamera;



    void Update()
    {
        Vector3 relativePos = portalA.InverseTransformPoint(playerCamera.position);
        Vector3 portalCameraPos = portalB.TransformPoint(relativePos);
        portalCamera.transform.position = portalCameraPos;

        Quaternion relativeRot = Quaternion.Inverse(portalA.rotation) * playerCamera.rotation;
        portalCamera.transform.rotation = portalB.rotation * relativeRot;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Teleport the player to the other portal's position and rotation
            other.transform.position = portalB.position;
            other.transform.rotation = portalB.rotation;
        }
    }
}
