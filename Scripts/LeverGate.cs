using UnityEngine;

public class LeverGate : MonoBehaviour
{
    public Transform gate;
    public float openAngle = 90f;
    public float speed = 3f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool opening;

    void Start()
    {
        closedRotation = gate.rotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        if (opening)
        {
            gate.rotation = Quaternion.Slerp(
                gate.rotation,
                openRotation,
                Time.deltaTime * speed
            );
        }
    }

    public void OpenGate()
    {
        opening = true;
    }
}