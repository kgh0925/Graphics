using UnityEngine;

public class Aim : MonoBehaviour
{
    public Transform MuzzlePoint;
    public Transform Target;
    public Projectile Prefeb;
    public float AttackDelay = 0.5f;
    public float fireAngleThreshold = 5f; 

    float LastAttackTime = -999f;
    public bool IsAimed { get; private set; }

    private void Update()
    {
        if (Target == null || MuzzlePoint == null) return;

        Vector3 dirToTarget = (Target.position - MuzzlePoint.position).normalized;
        Vector3 forward = MuzzlePoint.forward;
        float angle = Vector3.Angle(forward, dirToTarget);
        IsAimed = angle <= fireAngleThreshold;
        Debug.Log($"F : Angle: {angle}, IsAimed: {IsAimed}");
        if (IsAimed && Time.time > LastAttackTime + AttackDelay)
        {
            Debug.Log($" T : Angle: {angle}, IsAimed: {IsAimed}");
            LastAttackTime = Time.time;
            Projectile Spawn = Instantiate(Prefeb, MuzzlePoint.position, Quaternion.identity);
            Spawn.Initialize(dirToTarget);
        }
    }


}
