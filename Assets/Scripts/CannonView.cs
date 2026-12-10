using UnityEngine;

public class CannonView : MonoBehaviour
{
    [SerializeField] private Transform muzzle;
    [SerializeField] private SpriteRenderer shotPreview;

    private readonly Color[] colors =
    {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        Color.magenta
    };

    public Vector3 MuzzlePosition =>
        muzzle.position;

    public void AimAt(Vector3 target)
    {
        Vector3 direction =
            target - transform.position;

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0, 0, angle - 90f);
    }

    public void SetPreviewColor(int colorId)
    {
        shotPreview.color =
            colors[colorId % colors.Length];
    }
}