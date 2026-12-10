using UnityEngine;

public class BallController
{
    private BallModel model;
    private BallView view;
    private PathView path;

    public BallModel Model => model;

    public BallView View => view;

    public BallController(
        BallModel model,
        BallView view,
        PathView path)
    {
        this.model = model;
        this.view = view;
        this.path = path;

        view.SetColor(model.ColorId);
        UpdateView();
    }

    public void Move(float speed, float deltaTime)
    {
        model.Distance += speed * deltaTime;
        UpdateView();
    }

    public void SetDistance(float distance)
    {
        model.Distance = distance;
        UpdateView();
    }

    private void UpdateView()
    {
        view.transform.position =
            path.GetPositionAtDistance(model.Distance);
    }

    public void Release()
    {
        view.DeactivateObject();
    }
}