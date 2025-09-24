using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private CinemachineCamera cineCamera;
    private CinemachineBasicMultiChannelPerlin perlin;

    private float shakeTimer;
    private float shakeTimerTotal;
    private float startingIntensity;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        cineCamera = GetComponent<CinemachineCamera>();
        perlin = cineCamera.GetCinemachineComponent(CinemachineCore.Stage.Noise) as CinemachineBasicMultiChannelPerlin;
    }

    public void ShakeCamera(float intensity, float time)
    {
        if (perlin == null)
        {
            Debug.LogError("Null");
            return;
        }

        perlin.AmplitudeGain = intensity;
        startingIntensity = intensity;
        shakeTimerTotal = time;
        shakeTimer = time;
    }

    private void Update()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            if (perlin != null)
            {
                float t = 1f - (shakeTimer / shakeTimerTotal);
                perlin.AmplitudeGain = Mathf.Lerp(startingIntensity, 0f, t);
            }
        }
    }
}
