

public class GameSession
{
    public bool HasVisitedAnomaly { get; private set; }

    public void UpdateVisitedAnomaly(bool visited)
    {
        HasVisitedAnomaly = visited;
    }
}
