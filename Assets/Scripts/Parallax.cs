using UnityEngine;


public class Parallax : MonoBehaviour
{
    public Transform cam;
    public float amount = 0.5f;

    void LateUpdate()
    {
        transform.position = new Vector3(cam.position.x * amount, transform.position.y, transform.position.z);
    }
}
