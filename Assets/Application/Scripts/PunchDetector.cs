using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PunchDetector : MonoBehaviour
{
    [Header("VR Controller")]
    public XRController controller;
    
    private void OnTriggerEnter(Collider other)
    {
        Obstacle obstacle = other.GetComponent<Obstacle>();
        if (obstacle != null)
        {
            obstacle.OnPunched(Vector3.zero);
            AddHapticFeedback();
        }
    }
    
    private void AddHapticFeedback()
    {
        if (controller != null)
        {
            controller.SendHapticImpulse(0.8f, 0.2f);
        }
    }
}