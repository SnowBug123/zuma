using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    private ProjectileView view;
    private BallChainController chain;
    private ComponentPool<ProjectileView> pool;

    private Vector2 direction;
    private float speed;
    private int colorId;

    private bool isActive;

    public void Initialize(
        ProjectileView view,
        BallChainController chain,
        ComponentPool<ProjectileView> pool,
        Vector2 direction,
        float speed,
        int colorId)
    {
        this.view = view;
        this.chain = chain;
        this.pool = pool;
        this.direction = direction.normalized;
        this.speed = speed;
        this.colorId = colorId;

        isActive = true;

        view.SetColor(colorId);
    }

    private void Update()
    {
        if (!isActive)
            return;

        transform.position +=
            (Vector3)(direction * speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x) > 20f ||
            Mathf.Abs(transform.position.y) > 20f)
        {
            ReturnToPool();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive)
            return;

        if (other.GetComponentInParent<BallView>() != null)
        {
            isActive = false;

            chain.InsertBall(transform.position, colorId);

            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        isActive = false;
        pool.Release(view);
    }
}