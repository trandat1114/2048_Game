namespace _2048.Systems;

public class ScoreSystem
{
    public int Score { get; private set; }
    public int BestScore { get; private set; }

    public ScoreSystem(int bestScore = 0)
    {
        BestScore = bestScore;
    }

    public void Reset()
    {
        Score = 0;
    }

    public void Add(int amount)
    {
        Score += amount;
        if (Score > BestScore)
            BestScore = Score;
    }
}
