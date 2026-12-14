using UnityEngine;
public class Obstacle : MonoBehaviour
{
    private bool scored = false;
    private void OnEnable()
    {
        scored = false;
    }
    private void Update()
    {
        if (!GameManager.Instance.IsRunning) return;
        transform.position += Vector3.left * GameManager.Instance.WorldSpeed * Time.deltaTime;
        if (transform.position.x < -14f)
        {
            ObjectPool.Instance.ReturnObstacle(gameObject);
        }
    }
}
