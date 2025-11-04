using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ParticleInteractionController : MonoBehaviour
{
    public float shakeIntensity = 10f;
    public float shakeDuration = 1f;
    public int shakeVibrato = 10;
    public float shakeElasticity = 1f;
    public float maxMoveSpeed = 10f;
    
    public float maxPunchMultiplier = 3f;
    
    public List<AudioClip> leaveSounds = new List<AudioClip>();
    public List<AudioClip> stoneSounds = new List<AudioClip>();
    
    public float minPitchRange = 0.5f;
    
    public float maxPitchRange = 1.5f;

    public Vector3 positionLastFrame;
    public AudioSource audioSource;



    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        positionLastFrame = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Ploppable")
        {
            Vector3 punchDirection = (transform.position - positionLastFrame);
            punchDirection = Vector3.Cross(punchDirection, Vector3.down);
            float punchIntensity = punchDirection.magnitude;
            punchDirection = punchDirection.normalized;
            punchIntensity = punchIntensity.Remap(0f, maxMoveSpeed, 1f, maxPunchMultiplier);

            other.transform.DOBlendablePunchRotation(punchDirection * punchIntensity * shakeIntensity, shakeDuration, shakeVibrato, shakeElasticity);

            AudioClip sound = null;
            if (other.name.Contains("tree") || other.name.Contains("dead")) sound = leaveSounds[Random.Range(0, leaveSounds.Count)];
            else if (other.name.Contains("stone")) sound = stoneSounds[Random.Range(0, stoneSounds.Count)];

            audioSource.pitch = Random.Range(minPitchRange, maxPitchRange);
            if (sound != null) audioSource.PlayOneShot(sound);
        }
    }
}
