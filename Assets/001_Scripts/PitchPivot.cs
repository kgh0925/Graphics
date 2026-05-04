using UnityEngine;

public class PitchPivot : MonoBehaviour
{
    public float RotationSpeedF = 10.0f;
    public Transform Target;
    public float MinPitch;
    public float MaxPitch;
    private void Update()
    {
        if (Target == null) return;

        Vector3 dir = Target.position - transform.position;

        if (dir.sqrMagnitude < 0.0001f) return;

        float horizontalDist = new Vector2(dir.x, dir.z).magnitude;

        float angle = Mathf.Atan2(dir.y, horizontalDist) * Mathf.Rad2Deg;
        angle = Mathf.Clamp(angle,-MaxPitch,-MinPitch);
        Quaternion targetRot = Quaternion.Euler(-angle, 0f, 0f);
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRot,
            RotationSpeedF * Time.deltaTime
        );
    }


}
