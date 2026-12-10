using UnityEngine;

public class CannonController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private CannonView cannonView;

    [SerializeField] private float projectileSpeed = 12f;
    [SerializeField] private float shootDelay = 0.4f;

    private BallChainController chain;
    private ComponentPool<ProjectileView> projectilePool;

    private float nextShootTime;

    private int currentColor;

    public void Initialize(
    BallChainController chain,
    ComponentPool<ProjectileView> projectilePool)
    {
        this.chain = chain;
        this.projectilePool = projectilePool;

        currentColor = Random.Range(0, 5);

        cannonView.SetPreviewColor(currentColor);
    }

    private void Update()
    {
        Aim();

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Aim()
    {
        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

        mousePosition.z = 0;

        cannonView.AimAt(mousePosition);
    }

    private void Shoot()
    {
        if (Time.time < nextShootTime)
            return;

        nextShootTime = Time.time + shootDelay;

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(
                Input.mousePosition
            );

        mousePosition.z = 0;

        Vector2 direction =
            (mousePosition - cannonView.MuzzlePosition).normalized;

        ProjectileView projectile =
            projectilePool.Get();

        projectile.ActivateObject(
            cannonView.MuzzlePosition
        );

        ProjectileController controller =
            projectile.GetComponent<ProjectileController>();

        controller.Initialize(
            projectile,
            chain,
            projectilePool,
            direction,
            projectileSpeed,
            currentColor
        );

        currentColor = Random.Range(0, 5);

        cannonView.SetPreviewColor(currentColor);
    }
}