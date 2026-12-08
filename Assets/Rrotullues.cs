using UnityEngine;

public class Rrotullues : MonoBehaviour
{
    public float shpejtesia = 90f;
    public Vector3 boshtiIRrotullimit = Vector3.up;

    void Update()
    {
        transform.Rotate(boshtiIRrotullimit * shpejtesia * Time.deltaTime);
    }
}