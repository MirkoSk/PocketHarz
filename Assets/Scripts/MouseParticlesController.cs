using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseParticlesController : MonoBehaviour
{

    public float spawnDelay = 1f;
    public new ParticleSystem particleSystem = null;
    public float flightHeight = 1f;
    public LayerMask rayLayerMask = new LayerMask();

    public bool active;
    public AudioSource audioSource;


    private void OnEnable()
    {
        audioSource = GetComponent<AudioSource>();

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        PlopUpController.plopInCompleted += Activate;
    }

    private void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        PlopUpController.plopInCompleted -= Activate;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!active) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 30.0f, rayLayerMask))
        {
            if (!particleSystem.isPlaying) particleSystem.Play();

            particleSystem.transform.position = hit.point + Vector3.up * flightHeight;
        }
        else if (particleSystem.isPlaying)
        {
            particleSystem.Stop();
        }
    }



    void Activate()
    {
        StartCoroutine(Wait(spawnDelay, () =>
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.lockState = CursorLockMode.Confined;
            particleSystem.Play();
            audioSource?.Play();
            StartCoroutine(Wait(2f, () => { active = true; }));
        }));
    }

    IEnumerator Wait(float delay, System.Action onComplete)
    {
        yield return new WaitForSeconds(delay);

        onComplete.Invoke();
    }
}
