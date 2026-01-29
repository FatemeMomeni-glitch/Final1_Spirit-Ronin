using UnityEngine;

[System.Serializable]
public struct SwipeData
{
    public Vector2 startPos;
    public Vector2 endPos;
    public Vector2 direction;
    public float distance;
    public float duration;
}
