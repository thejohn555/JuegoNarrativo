using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(AudioLowPassFilter))]
public class CustomSpatialVolume : MonoBehaviour
{
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float maxDistance;
    [SerializeField] private float minDistance;
    [SerializeField] private float minVolume;
    [SerializeField] private float maxVolume;
    [Header("Valor máximo del lowPassFilter")]
    [SerializeField] private float maxCutoff;

    private AudioSource audioSource;
    private AudioLowPassFilter lowPass;
    private float distance;
    private float percentage;
    private float volume;
    private float cutOff;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        lowPass = GetComponent<AudioLowPassFilter>();
    }

    private void Attenuation()
    {
        distance = Vector3.Distance(this.transform.position, targetTransform.transform.position);
        if (distance < maxDistance)
        {
            if (distance < minDistance)
            {
                audioSource.volume = maxVolume;
                lowPass.cutoffFrequency = 22000f;
            }
            else
            {
                percentage = distance / maxDistance;
                volume = Mathf.Lerp(maxVolume, minVolume, percentage);
                cutOff = Mathf.Lerp(maxCutoff, 22000f, percentage);
                audioSource.volume = volume;
                lowPass.cutoffFrequency = cutOff;
            }
        }
        else
        {
            audioSource.volume = 0;
        }
    }

    private void Update()
    {
        Attenuation();
    }
}