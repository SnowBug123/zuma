public class GameModel
{
    public int Score { get; private set; }

    public bool IsGameOver { get; private set; }

    public bool IsVictory { get; private set; }

    public void AddScore(int amount)
    {
        if (!IsGameOver && !IsVictory)
            Score += amount;
    }

    public void SetGameOver()
    {
        IsGameOver = true;
    }

    public void SetVictory()
    {
        IsVictory = true;
    }
}