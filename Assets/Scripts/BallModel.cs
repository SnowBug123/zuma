public class BallModel
{
    public int ColorId { get; private set; }

    public float Distance { get; set; }

    public BallModel(int colorId, float distance)
    {
        ColorId = colorId;
        Distance = distance;
    }
}