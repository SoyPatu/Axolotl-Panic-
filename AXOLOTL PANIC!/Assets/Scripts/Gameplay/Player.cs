
using UnityEngine;
using Dino.Utility.Audio;

public class Player : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    private bool muerto = false;

    void Start()
    {
        InputManager.Instance.OnTapEvent += Tap;
        InputManager.Instance.OnContinousEvent += HandleContinuousInput;
    }

    public void Tap(bool isTouching)
    {
        if (muerto) return;

        spriteRenderer.color = isTouching ? Color.red : Color.white;
    }

    private void HandleContinuousInput(Vector2 position)
    {
        if (muerto) return;

        Vector2 spritePos = Camera.main.ScreenToWorldPoint(position);
        transform.position = new Vector3(spritePos.x, -4f, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (muerto) return;

        if (collision.CompareTag("Bullet"))
        {
            muerto = true;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySound("GameOverSound");
            }

            GameManager.Instance.PlayerDied();

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnTapEvent -= Tap;
            InputManager.Instance.OnContinousEvent -= HandleContinuousInput;
        }
    }
}
