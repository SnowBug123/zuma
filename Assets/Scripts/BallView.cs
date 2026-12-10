using UnityEngine;

public class BallView : PooledObjectTemplate
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    private static readonly Color[] Colors =
    {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        new Color(1f, 0f, 1f)
    };

    public void SetColor(int colorId)
    {
        spriteRenderer.color =
            Colors[colorId % Colors.Length];
    }

    protected override void OnActivated()
    {
        spriteRenderer.enabled = true;
    }

    protected override void OnDeactivating()
    {
        spriteRenderer.enabled = false;
    }
}