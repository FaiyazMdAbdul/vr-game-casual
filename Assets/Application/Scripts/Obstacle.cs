using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public string obstacleType;
    public bool canBePunched = true;
    public bool canBeDodged = true;
    
    [Header("Visual Settings")]
    public GameObject destroyEffect;
    public Color obstacleColor = Color.red;
    
    private Vector3 moveDirection;
    private float moveSpeed;
    private bool hasHitPlayer = false;
    private Camera playerCamera;
    
    private void Awake()
    {
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            playerCamera = FindAnyObjectByType<Camera>();
        }
        
        SetupVisuals();
    }
    
    private void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
        
        if (Vector3.Distance(transform.position, playerCamera.transform.position) > 20f)
        {
            DestroyObstacle();
        }
        
        CheckPlayerCollision();
    }
    
    public void Initialize(float speed)
    {
        moveSpeed = speed;
        moveDirection = (playerCamera.transform.position - transform.position).normalized;
        
        Destroy(gameObject, 10f);
    }
    
    private void SetupVisuals()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = obstacleColor;
        }
    }
    
    private void CheckPlayerCollision()
    {
        if (hasHitPlayer) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, playerCamera.transform.position);
        
        // Only hit if obstacle gets very close to head (0.5f) and wasn't punched/dodged
        if (distanceToPlayer < 0.2f)
        {
            OnPlayerHit();
        }
    }
    
    public void OnPunched(Vector3 punchDirection)
    {
        if (!canBePunched || hasHitPlayer) return;
        
        hasHitPlayer = true;
        GameManager.Instance?.ObstacleCleared();
        
        if (destroyEffect != null)
        {
            Instantiate(destroyEffect, transform.position, Quaternion.identity);
        }
        
        DestroyObstacle();
    }
    
    public void OnDodged()
    {
        if (!canBeDodged || hasHitPlayer) return;
        
        hasHitPlayer = true;
        GameManager.Instance?.ObstacleCleared();
        
        DestroyObstacle();
    }
    
    private void OnPlayerHit()
    {
        if (hasHitPlayer) return;
        
        hasHitPlayer = true;
        GameManager.Instance?.ObstacleHit();
        
        DestroyObstacle();
    }
    
    private void DestroyObstacle()
    {
        Destroy(gameObject);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerHit();
        }
    }
}