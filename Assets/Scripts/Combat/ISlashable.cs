using UnityEngine;

public interface ISlashable
{
    void OnSlashed(SlashContext ctx);
}

public struct SlashContext
{
    public Vector2 worldStart;
    public Vector2 worldEnd;
    public Vector2 dir;      // normalized
    public float speed;

    public SlashContext(Vector2 ws, Vector2 we, Vector2 dirNorm, float spd)
    {
        worldStart = ws;
        worldEnd = we;
        dir = dirNorm;
        speed = spd;
    }
}
