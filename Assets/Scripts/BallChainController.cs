using System;
using System.Collections.Generic;
using UnityEngine;

public class BallChainController : MonoBehaviour
{
    [SerializeField] private float ballSpeed = 1.2f;
    [SerializeField] private float ballSpacing = 0.55f;
    [SerializeField] private int initialBallCount = 15;

    private PathView path;
    private ComponentPool<BallView> ballPool;

    private List<BallController> balls =
        new List<BallController>();

    public event Action OnGameOver;
    public event Action<int> OnBallsDestroyed;
    public event Action OnVictory;

    private bool isRunning;


    public void Initialize(
        PathView path,
        ComponentPool<BallView> ballPool)
    {
        this.path = path;
        this.ballPool = ballPool;

        SpawnInitialBalls();

        isRunning = true;
    }

    private void SpawnInitialBalls()
    {
        for (int i = 0; i < initialBallCount; i++)
        {
            int colorId = UnityEngine.Random.Range(0, 5);

            float distance =
                (initialBallCount - 1 - i) * ballSpacing;

            BallController ball =
                CreateBall(colorId, distance);

            balls.Add(ball);
        }
    }

    private BallController CreateBall(
        int colorId,
        float distance)
    {
        BallView view = ballPool.Get();

        Vector3 position =
            path.GetPositionAtDistance(distance);

        view.ActivateObject(position);
        view.SetColor(colorId);

        BallModel model =
            new BallModel(colorId, distance);

        BallController controller =
            new BallController(model, view, path);

        return controller;
    }

    private void Update()
    {
        if (!isRunning)
            return;

        for (int i = 0; i < balls.Count; i++)
        {
            balls[i].Move(ballSpeed, Time.deltaTime);
        }

        CheckEndOfPath();
    }

    private void CheckEndOfPath()
    {
        if (balls.Count == 0)
            return;

        if (balls[0].Model.Distance >= path.PathLength)
        {
            isRunning = false;
            OnGameOver?.Invoke();
        }
    }

    public void InsertBall(Vector3 hitPosition, int colorId)
    {
        if (!isRunning)
            return;

        if (balls.Count == 0)
        {
            balls.Add(CreateBall(colorId, 0f));
            return;
        }

        int insertIndex = 0;
        float minDistance = float.MaxValue;

        for (int i = 0; i < balls.Count; i++)
        {
            float distance = Vector3.Distance(
                balls[i].Model.Distance >= 0
                    ? balls[i].Model.Distance * Vector3.right
                    : Vector3.zero,
                Vector3.zero
            );

            distance = Vector3.Distance(
                balls[i].Model.Distance == 0
                    ? Vector3.zero
                    : path.GetPositionAtDistance(
                        balls[i].Model.Distance),
                hitPosition
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                insertIndex = i;
            }
        }

        float insertDistance =
            balls[insertIndex].Model.Distance;

        for (int i = insertIndex; i < balls.Count; i++)
        {
            balls[i].SetDistance(
                balls[i].Model.Distance - ballSpacing
            );
        }

        BallController newBall =
            CreateBall(colorId, insertDistance);

        balls.Insert(insertIndex, newBall);

        CheckMatches(insertIndex);
    }

    private void CheckMatches(int index)
    {
        if (balls.Count == 0)
            return;

        int left = index;
        int right = index;

        int colorId = balls[index].Model.ColorId;

        while (left > 0 &&
               balls[left - 1].Model.ColorId == colorId)
        {
            left--;
        }

        while (right < balls.Count - 1 &&
               balls[right + 1].Model.ColorId == colorId)
        {
            right++;
        }

        int matchCount = right - left + 1;

        if (matchCount < 3)
            return;

        for (int i = left; i <= right; i++)
        {
            ballPool.Release(
                GetBallView(balls[i])
            );
        }

        balls.RemoveRange(left, matchCount);

        for (int i = left; i < balls.Count; i++)
        {
            balls[i].SetDistance(
                balls[i].Model.Distance +
                matchCount * ballSpacing
            );
        }

        OnBallsDestroyed?.Invoke(matchCount);

        if (balls.Count == 0)
        {
            isRunning = false;
            OnVictory?.Invoke();
        }
    }

    private BallView GetBallView(BallController controller)
    {
        return controllerView(controller);
    }

    private BallView controllerView(BallController controller)
    {
        return controller.View;
    }
}