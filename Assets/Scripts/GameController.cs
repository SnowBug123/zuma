using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private BallChainController chain;
    [SerializeField] private CannonController cannon;
    [SerializeField] private GameHUDView hud;

    private GameModel model;

    private void Awake()
    {
        model = new GameModel();

        chain.OnBallsDestroyed += HandleBallsDestroyed;
        chain.OnGameOver += HandleGameOver;
        chain.OnVictory += HandleVictory;
    }

    public void StartGame(
        ComponentPool<BallView> ballPool,
        ComponentPool<ProjectileView> projectilePool,
        PathView path)
    {
        chain.Initialize(path, ballPool);

        cannon.Initialize(chain, projectilePool);

        hud.UpdateScore(model.Score);
        hud.ShowMessage("");
    }

    private void HandleBallsDestroyed(int count)
    {
        model.AddScore(count * 10);

        hud.UpdateScore(model.Score);
    }

    private void HandleGameOver()
    {
        model.SetGameOver();

        hud.ShowGameOver(model.Score);
    }

    private void HandleVictory()
    {
        model.SetVictory();

        hud.ShowVictory(model.Score);
    }
    private void OnDestroy()
    {
        if (chain == null)
            return;

        chain.OnBallsDestroyed -= HandleBallsDestroyed;
        chain.OnGameOver -= HandleGameOver;
        chain.OnVictory -= HandleVictory;
    }
}