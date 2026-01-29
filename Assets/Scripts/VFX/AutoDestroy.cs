using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float life = 1f;

    private void Start()
    {
        Destroy(gameObject, life);
    }
}
