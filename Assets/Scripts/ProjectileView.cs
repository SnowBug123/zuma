using UnityEngine;

public class ProjectileView : PooledObjectTemplate
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    private static readonly Color[] Colors =
    {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        Color.magenta
    };

    public void SetColor(int colorId)
    {
        spriteRenderer.color =
            Colors[colorId % Colors.Length];

        spriteRenderer.sortingOrder = 3;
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