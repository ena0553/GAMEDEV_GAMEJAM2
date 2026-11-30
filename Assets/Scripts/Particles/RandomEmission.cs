using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class RandomEmission : MonoBehaviour
{
    [Range(0, 10)]
    [SerializeField] private float intervalLengthInSeconds;
    [Range(0, 1)]
    [SerializeField] private float chancePerInterval;
    private ParticleSystem particles;

    void Start()
    {
        particles = GetComponent<ParticleSystem>();
        StartCoroutine(EmitRoutine());
    }

    IEnumerator EmitRoutine()
    {
        var wait = new WaitForSeconds(intervalLengthInSeconds);
        while (true)
        {
            if (Random.value < chancePerInterval)
            {
                particles.Play();
            }
            yield return wait;
        }
    }
}