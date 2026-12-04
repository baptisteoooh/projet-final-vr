using System.Collections;
using UnityEngine;

/// <summary>
/// Fait « buguer » un objet : de temps en temps il tremble et saute de
/// quelques centimètres pendant une fraction de seconde, puis revient à sa place.
/// À mettre sur les chaises coincées dans les murs, le sol ou le plafond.
/// </summary>
public class Glitch : MonoBehaviour
{
    [SerializeField] Vector2 pauseEntreGlitchs = new Vector2(3f, 12f);
    [SerializeField] Vector2 dureeGlitch = new Vector2(0.08f, 0.35f);
    [SerializeField] float amplitudePosition = 0.04f;
    [SerializeField] float amplitudeRotation = 4f;

    Vector3 positionDepart;
    Quaternion rotationDepart;

    void Awake()
    {
        positionDepart = transform.localPosition;
        rotationDepart = transform.localRotation;
    }

    void OnEnable()
    {
        StartCoroutine(Boucle());
    }

    IEnumerator Boucle()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(pauseEntreGlitchs.x, pauseEntreGlitchs.y));

            float fin = Time.time + Random.Range(dureeGlitch.x, dureeGlitch.y);
            while (Time.time < fin)
            {
                transform.localPosition = positionDepart + Random.insideUnitSphere * amplitudePosition;
                transform.localRotation = rotationDepart * Quaternion.Euler(Random.insideUnitSphere * amplitudeRotation);
                yield return new WaitForSeconds(Random.Range(0.02f, 0.06f));
            }
            Remettre();
        }
    }

    void Remettre()
    {
        transform.localPosition = positionDepart;
        transform.localRotation = rotationDepart;
    }

    void OnDisable()
    {
        Remettre();
    }
}
