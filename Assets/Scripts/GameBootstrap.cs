using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private BallView ballPrefab;
    [SerializeField] private ProjectileView projectilePrefab;

    [Header("Game Objects")]
    [SerializeField] private PathView path;
    [SerializeField] private BallChainController chain;
    [SerializeField] private CannonController cannon;
    [SerializeField] private GameController gameController;

    private ComponentPool<BallView> ballPool;
    private ComponentPool<ProjectileView> projectilePool;

    private void Start()
    {
        ballPool = new ComponentPool<BallView>(
            ballPrefab,
            30,
            transform
        );

        projectilePool = new ComponentPool<ProjectileView>(
            projectilePrefab,
            10,
            transform
        );

        gameController.StartGame(
            ballPool,
            projectilePool,
            path
        );
    }
}