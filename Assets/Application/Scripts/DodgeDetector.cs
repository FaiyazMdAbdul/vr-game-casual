using UnityEngine;

public class DodgeDetector : MonoBehaviour
{
    [Header("Dodge Settings")]
    public float dodgeThreshold = 0.3f;
    public float dodgeRadius = 2f;
    public LayerMask obstacleLayer = 1;
    
    private Camera playerCamera;
    private Vector3 lastHeadPosition;
    
    private void Start()
    {
        playerCamera = Camera.main;
        if (playerCamera == null)
            playerCamera = FindObjectOfType<Camera>();
            
        lastHeadPosition = playerCamera.transform.position;
    }
    
    private void Update()
    {
        CheckForDodge();
        lastHeadPosition = playerCamera.transform.position;
    }
    
    private void CheckForDodge()
    {
        Vector3 headMovement = playerCamera.transform.position - lastHeadPosition;
        float horizontalMovement = new Vector3(headMovement.x, 0, headMovement.z).magnitude;
        
        if (horizontalMovement > dodgeThreshold)
        {
            CheckForDodgedObstacles();
        }
    }
    
    private void CheckForDodgedObstacles()
    {
        Collider[] nearbyObstacles = Physics.OverlapSphere(playerCamera.transform.position, dodgeRadius, obstacleLayer);
        
        foreach (Collider obstacleCollider in nearbyObstacles)
        {
            Obstacle obstacle = obstacleCollider.GetComponent<Obstacle>();
            if (obstacle != null)
            {
                Vector3 directionToObstacle = (obstacleCollider.transform.position - playerCamera.transform.position).normalized;
                Vector3 headMovement = (playerCamera.transform.position - lastHeadPosition).normalized;
                
                float dodgeAngle = Vector3.Dot(directionToObstacle, headMovement);
                
                if (dodgeAngle < -0.5f)
                {
                    obstacle.OnDodged();
                }
            }
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        if (playerCamera != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(playerCamera.transform.position, dodgeRadius);
        }
    }
}