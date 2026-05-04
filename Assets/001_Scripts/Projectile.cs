using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 5.0f;
    public float LifeTime = 2f;

    Vector3 MoveDirection = Vector3.forward;
    private void OnEnable()
    {
        Destroy(gameObject,LifeTime);
    }

    public void Initialize(Vector3 Direction)
    {
        if(Direction == Vector3.zero)
        {
            Direction = transform.forward;
        }
        MoveDirection = Direction.normalized;

        transform.rotation = Quaternion.LookRotation(MoveDirection);
    }

    private void Update()
    {
        transform.position += MoveDirection * speed * Time.deltaTime;
    }
}
