using UnityEngine;

public class InputSFXListener : MonoBehaviour
{
    private void OnEnable()
    {
        InputManager.OnTap += OnTap;
        InputManager.OnSwipe += OnSwipe;
    }

    private void OnDisable()
    {
        InputManager.OnTap -= OnTap;
        InputManager.OnSwipe -= OnSwipe;
    }

    private void OnTap(Vector2 pos)
    {
        AudioManager.I?.Play(AudioManager.I.tap);
    }

    private void OnSwipe(SwipeData swipe)
    {
        AudioManager.I?.Play(AudioManager.I.swipe);
    }
}
