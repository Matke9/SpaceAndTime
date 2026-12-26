using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // A stick has to be pushed at least this far to count as a direction.
    private const float MoveThreshold = 0.5f;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Sprite deathSprite;
    private SpriteRenderer spriteRenderer;
    private bool death = false;
    private Transform playerTransform;
    private Rigidbody2D playerRigidbody2D;
    private int lastInput = 1;
    private float sideWoddle = 0.5f;
    private float currentWoddle = 0f;
    private float yRotation = 0f;
    private int key = 0;
    private IGameState _state;

    public int GetLastInput()
    {
        return lastInput;
    }

    private void Start()
    {
        spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
        playerTransform = GetComponent<Transform>();
        playerRigidbody2D = GetComponent<Rigidbody2D>();

        _state = GameSystems.State;
        if (_state != null)
            _state.PlayerDied += Die;
    }

    private void OnDestroy()
    {
        if (_state != null)
            _state.PlayerDied -= Die;
    }

    private void Update()
    {
        var state = GameSystems.State;
        if ((state == null || !state.IsPaused) && death == false)
        {
            Vector2 move = GameInput.Move;
            bool pressedUp = move.y > MoveThreshold;
            bool pressedDown = move.y < -MoveThreshold;
            bool pressedLeft = move.x < -MoveThreshold;
            bool pressedRight = move.x > MoveThreshold;
            int moveUpDown = 0;
            int moveLeftRight = 0;

            if (pressedUp && !pressedDown)
            {
                moveUpDown = 1;
            }
            else if (!pressedUp && pressedDown)
            {
                moveUpDown = -1;
            }

            if (pressedLeft && !pressedRight)
            {
                moveLeftRight = -1;
            }
            else if (!pressedLeft && pressedRight)
            {
                moveLeftRight = 1;
            }

            if (pressedLeft && Mathf.RoundToInt(Mathf.Abs(playerTransform.rotation.y)) == 1)
            {
                yRotation = 0;
            }
            else if (pressedRight && playerTransform.rotation.y == 0f)
            {
                yRotation = 180;
            }

            if (moveLeftRight != 0 || moveUpDown != 0)
            {

                currentWoddle += sideWoddle;
                ;

                if (Mathf.Abs(currentWoddle) > 10f)
                {

                    sideWoddle *= -1;
                    currentWoddle = Mathf.Sign(currentWoddle) * 10f;
                }

                playerTransform.rotation = Quaternion.Euler(0, yRotation, currentWoddle);
                ;

            }

            playerRigidbody2D.linearVelocity = new Vector2(moveLeftRight * moveSpeed, moveUpDown * moveSpeed);

            if (pressedUp)
            {
                lastInput = 1;
            }
            else if (pressedDown)
            {
                lastInput = 2;
            }
            else if (pressedLeft)
            {
                lastInput = 3;
            }
            else if (pressedRight)
            {
                lastInput = 4;
            }
        }
    }
    public void Die()
    {
        spriteRenderer.sprite = deathSprite;
        death = true;
        playerRigidbody2D.linearVelocity = Vector2.zero;   
    }
    
    public void PickUpKey()
    {
        key++;
    }
    public bool UseKey()
    {
        if (key > 0)
        {
            key--;
            return true;
        }

        return false;
    }
}
