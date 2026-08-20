using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class BasePlayer : MonoBehaviour
{
    [Header("Lane Settings")]
    // X positions for each lane
    public float[] laneXPositions = new float[] { -2f, 0f, 2f };
    // How fast to interpolate between lanes
    public float laneSwitchSpeed = 10f;
    public float rotationAngle = 20f;

    public float rotationSpeed = 10f;
    private int currentLane = 1;    // start in middle lane (index 1)
    private Vector3 targetPosition;
    private Quaternion targetRotation = Quaternion.identity;
    public float forwardSpeed = 5f;

    public ParticleSystem hit;

    public AudioSource coin;

    public GameObject btn1;
    public GameObject btn2;

    [Header("Banking Settings")]
    public float bankAngle = 20f;
    public float bankDuration = 0.1f;


    [Tooltip("Duration of the shake in seconds")]
    public float shakeDuration = 0.2f;
    [Tooltip("Magnitude of shake movement")]
    public float shakeMagnitude = 0.1f;


    public Transform camTransform;
    private Vector3 camOriginalPos;


    void Start()
    {
        // Initialize car to middle lane
        currentLane = 1;
        targetPosition = new Vector3(laneXPositions[currentLane], transform.position.y, transform.position.z);
        transform.position = targetPosition;

        camTransform = Camera.main.transform;
        camOriginalPos = camTransform.localPosition;
    }

    void Update()
    {
        if (!GameManager.Instance.GameState)
            return;


        


        HandleInput();
        MoveToLane();
        MoveForward();
        SmoothRotation();
    }

    private void MoveForward()
    {
        transform.Translate(Vector3.up * forwardSpeed * Time.deltaTime); // Moves upward on Y-axis
    }

    private void HandleInput()
    {
        // Move left
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            currentLane = Mathf.Clamp(currentLane - 1, 0, laneXPositions.Length - 1);
            targetPosition = new Vector3(laneXPositions[currentLane], transform.position.y, transform.position.z);
        }

        // Move right
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            currentLane = Mathf.Clamp(currentLane + 1, 0, laneXPositions.Length - 1);
            targetPosition = new Vector3(laneXPositions[currentLane], transform.position.y, transform.position.z);
        }
    }

    private void MoveToLane()
    {
        // Smoothly interpolate position towards the target lane
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * laneSwitchSpeed
        );


        // once you’re basically there, reset tilt
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            targetRotation = Quaternion.identity;
    }

    public void MoveLeft() { 
        ChangeLane(-1);
        GameManager.Instance.Tap.Play();
    }
    public void MoveRight() { 
        ChangeLane(+1);
        GameManager.Instance.Tap.Play();
    }

    private void SmoothRotation()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    private void ChangeLane(int delta)
    {
        currentLane = Mathf.Clamp(currentLane + delta, 0, laneXPositions.Length - 1);
        targetPosition = new Vector3(laneXPositions[currentLane], transform.position.y, transform.position.z);

        // tilt in the right direction
        float z = (delta < 0) ? rotationAngle : -rotationAngle;
        targetRotation = Quaternion.Euler(0f, 0f, z);
    }

    public void GameOver()
    {
        GameManager.Instance.GameOver();
    }

    public void Reset()
    {
        // Reset to middle lane on restart, if desired
        currentLane = 1;
        float startY = -2.38f;
        targetPosition = new Vector3(laneXPositions[currentLane], startY, transform.position.z);
        transform.position = targetPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bear"))
        {
            coin.Play();
           
            collision.gameObject.SetActive(false);
            //GameManager.Instance.AddScore
        }

    }
    private IEnumerator ShakeCamera(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float offsetX = (Random.value * 2f - 1f) * magnitude;
            float offsetY = (Random.value * 2f - 1f) * magnitude;
            camTransform.localPosition = camOriginalPos + new Vector3(offsetX, offsetY, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }
        camTransform.localPosition = camOriginalPos;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(ShakeCamera(shakeDuration, shakeMagnitude));
            hit.Play();
            btn1.SetActive(false);
            btn2.SetActive(false);

            GameOver();
        }
    }
}
