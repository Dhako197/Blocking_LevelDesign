using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Bloomcontroller : MonoBehaviour
{
    public Volume globalVolume;

    private Bloom bloom;
    private float timer;
    private bool hasPowerUp= false;

    public float duration = 2f;   
    public float minIntensity = 0f;
    public float maxIntensity = 50f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (globalVolume.profile.TryGet(out bloom))
        {
            bloom.intensity.overrideState = true;
        }
        else
        {
            Debug.LogError("Bloom no encontrado en el Volume Profile.");
        }
        
        Debug.Log(globalVolume);
        Debug.Log(bloom);
    }

    // Update is called once per frame
    void Update()
    {
        if (hasPowerUp && bloom != null)
        {
            timer += Time.deltaTime;

            // PingPong crea el efecto ida y vuelta
            float t = Mathf.PingPong(timer, duration) / duration;

            bloom.intensity.value = Mathf.Lerp(minIntensity, maxIntensity, t);

        }
    }

    public void ActivateBloom()
    {
        hasPowerUp = true;
        Debug.Log("Bloom activado");
    }
}
