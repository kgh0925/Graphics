using UnityEngine;

public class YawPivot : MonoBehaviour
{
    public float RotationSpeedF = 10.0f;
    public Transform Target;

    private void Update()
    {

        Vector3 target = Target.position - transform.position;
        target.y = 0f;

        if (target.sqrMagnitude < 0.0001f) return;
        Quaternion targetRot = Quaternion.LookRotation(target);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            RotationSpeedF * Time.deltaTime
        );
    }


}
