using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlopUpController : MonoBehaviour
{

    public delegate void plopInCompletedHandler();
    public static event plopInCompletedHandler plopInCompleted;

    public float plopDuration = 0.1f;
    public AnimationCurve plopAnimation = new AnimationCurve();
    public float initialDelay = 2f;
    public float maxTimeBetweenPlops = 1f;
    public AnimationCurve timeBetweenPlops = new AnimationCurve();
    
    public float timeBetweenPlopsOffset = 0f;
    
    public AudioClip plopSound = null;
    
    public float plopSoundDelay = 0.5f;
    
    public float minPitchRange = 0.5f;
    
    public float maxPitchRange = 1.5f;

    public List<Transform> ploppableTransforms = new List<Transform>();
    public List<Vector3> ploppableOriginalScales = new List<Vector3>();

    public AudioSource audioSource;



    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Setup Ploppables list
        GameObject[] ploppableGOs = GameObject.FindGameObjectsWithTag("Ploppable");
        for (int i = 0; i < ploppableGOs.Length; i++)
        {
            ploppableTransforms.Add(ploppableGOs[i].transform);
            ploppableOriginalScales.Add(ploppableGOs[i].transform.localScale);
            ploppableGOs[i].transform.localScale = Vector3.zero;
        }
    }

    void Start()
    {
        StartCoroutine(PlopInScene());
    }


    IEnumerator PlopInScene()
    {
        yield return new WaitForSeconds(initialDelay);

        for (int i = 0; i < ploppableTransforms.Count; i++)
        {
            ploppableTransforms[i].DOScale(ploppableOriginalScales[i], plopDuration).SetEase(plopAnimation);

            audioSource.pitch = Random.Range(minPitchRange, maxPitchRange);
            yield return new WaitForSeconds((plopDuration * plopSoundDelay) / audioSource.pitch);

            audioSource.PlayOneShot(plopSound);

            float waitTime = maxTimeBetweenPlops * timeBetweenPlops.Evaluate(((float) i / (float) ploppableTransforms.Count));
            float offset = 1 - Random.Range(-timeBetweenPlopsOffset, timeBetweenPlopsOffset);
            waitTime *= offset;
            yield return new WaitForSeconds(waitTime - (plopDuration * plopSoundDelay));
        }

        plopInCompleted?.Invoke();
    }
}
