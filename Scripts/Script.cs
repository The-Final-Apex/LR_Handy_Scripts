using UnityEngine;

public class ScreenEffects : MonoBehaviour
{
    [Header("Screen Shake")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.1f;
    
    [Header("Screen Flash")]
    [SerializeField] private GameObject flashPanel;
    [SerializeField] private float flashDuration = 0.2f;
    
    private Vector3 originalCameraPos;
    private Coroutine currentShake;
    private Coroutine currentFlash;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
            
        originalCameraPos = cameraTransform.localPosition;
        
        if (flashPanel != null)
            flashPanel.SetActive(false);
    }

    // Screen Shake
    public void ShakeScreen()
    {
        if (currentShake != null)
            StopCoroutine(currentShake);
            
        currentShake = StartCoroutine(ShakeRoutine());
    }
    
    public void ShakeScreen(float duration, float magnitude)
    {
        if (currentShake != null)
            StopCoroutine(currentShake);
            
        currentShake = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration = -1, float magnitude = -1)
    {
        float dur = (duration < 0) ? shakeDuration : duration;
        float mag = (magnitude < 0) ? shakeMagnitude : magnitude;
        
        float elapsed = 0f;
        
        while (elapsed < dur)
        {
            // Random shake offset
            float x = Random.Range(-1f, 1f) * mag;
            float y = Random.Range(-1f, 1f) * mag;
            
            cameraTransform.localPosition = originalCameraPos + new Vector3(x, y, 0);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Return to original position
        cameraTransform.localPosition = originalCameraPos;
        currentShake = null;
    }

    // Screen Flash
    public void FlashScreen(Color color)
    {
        if (currentFlash != null)
            StopCoroutine(currentFlash);
            
        currentFlash = StartCoroutine(FlashRoutine(color));
    }

    private IEnumerator FlashRoutine(Color color)
    {
        if (flashPanel == null) yield break;
        
        flashPanel.SetActive(true);
        flashPanel.GetComponent<UnityEngine.UI.Image>().color = color;
        
        // Fade out
        CanvasGroup cg = flashPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = flashPanel.AddComponent<CanvasGroup>();
        
        cg.alpha = 1f;
        
        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            cg.alpha = Mathf.Lerp(1f, 0f, elapsed / flashDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        flashPanel.SetActive(false);
        currentFlash = null;
    }

    // Common Effects
    public void FlashWhite() => FlashScreen(Color.white);
    public void FlashRed() => FlashScreen(Color.red);
    public void FlashBlack() => FlashScreen(Color.black);
}
