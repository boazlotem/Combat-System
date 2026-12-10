using UnityEngine;

public class FacingHelper : MonoBehaviour
{
    public void FaceDirection(float direction)
    {
        if (direction == 0)
        {
            return;
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
        transform.localScale = scale;
    }
}
