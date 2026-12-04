using System.Collections;
using UnityEngine;

/// <summary>
/// Joue la musique d'ambiance en boucle, avec une pause entre deux lectures.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class MusiqueAmbiance : MonoBehaviour
{
    [SerializeField] float pauseEntreLectures = 20f;   // secondes de silence avant de relancer

    AudioSource source;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.loop = false;
        StartCoroutine(Boucle());
    }

    IEnumerator Boucle()
    {
        while (true)
        {
            source.Play();
            yield return new WaitForSeconds(source.clip.length);   // attendre la fin de la musique
            yield return new WaitForSeconds(pauseEntreLectures);   // puis la pause
        }
    }
}
