using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the player sphere movement, jumping, pickup collection,
/// speed boost pads, hazard collision, and game state UI.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float speed = 10f;
    public float jumpForce = 6.5f;
    public float boostMultiplier = 1.8f;

    [Header("UI References")]
    public Text countText;
    public Text timerText;
    public Text winTextObject;
    public GameObject restartButtonObject;

    private Rigidbody rb;
    private int count;
    private int totalPickUps;
    private float elapsedTime;
    private bool gameEnded;
    private bool isGrounded;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction restartAction;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        restartAction = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        restartAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        restartAction.Disable();
    }

    void Start()
    {
        count = 0;
        elapsedTime = 0f;
        gameEnded = false;
        isGrounded = true;

        GameObject[] pickUps = GameObject.FindGameObjectsWithTag("PickUp");
        totalPickUps = pickUps.Length > 0 ? pickUps.Length : 12;

        SetCountText();
        UpdateTimerText();

        if (winTextObject != null)
        {
            winTextObject.gameObject.SetActive(false);
        }

        if (restartButtonObject != null)
        {
            restartButtonObject.SetActive(false);
        }
    }

    void Update()
    {
        if (restartAction.WasPressedThisFrame())
        {
            RestartGame();
            return;
        }

        if (gameEnded)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        UpdateTimerText();

        if (jumpAction.WasPressedThisFrame() && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        if (gameEnded)
        {
            return;
        }

        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 movement = new Vector3(moveInput.x, 0.0f, moveInput.y);
        rb.AddForce(movement * speed);
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.name == "Ground")
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.name == "Ground")
        {
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!gameEnded && collision.gameObject.CompareTag("Hazard"))
        {
            EndGame("Game Over!\nHit a Hazard", new Color(1f, 0.25f, 0.25f, 1f));
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameEnded)
        {
            return;
        }

        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
        else if (other.gameObject.CompareTag("BoostPad"))
        {
            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 boostDir = horizontalVel.sqrMagnitude > 0.1f ? horizontalVel.normalized : transform.forward;
            rb.AddForce(boostDir * speed * boostMultiplier, ForceMode.Impulse);
        }
        else if (other.gameObject.CompareTag("Hazard"))
        {
            EndGame("Game Over!\nHit a Hazard", new Color(1f, 0.25f, 0.25f, 1f));
        }
    }

    void SetCountText()
    {
        if (countText != null)
        {
            countText.text = $"Count: {count} / {totalPickUps}";
        }

        if (count >= totalPickUps && !gameEnded)
        {
            EndGame($"You Win!\nTime: {elapsedTime:F1}s", new Color(0.2f, 1f, 0.45f, 1f));
        }
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {elapsedTime:F1}s";
        }
    }

    void EndGame(string message, Color textColor)
    {
        gameEnded = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (winTextObject != null)
        {
            winTextObject.text = message;
            winTextObject.color = textColor;
            winTextObject.gameObject.SetActive(true);
        }

        if (restartButtonObject != null)
        {
            restartButtonObject.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
