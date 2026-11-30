using System.Collections;
using UnityEngine;

/// <summary>
/// Fait grésiller un groupe de néons : la lumière et les panneaux
/// s'éteignent brièvement à intervalles irréguliers.
/// </summary>
public class NeonGresillant : MonoBehaviour
{
    [SerializeField] Light lumiere;
    [SerializeField] Renderer[] panneaux;
    [SerializeField] Material materiauAllume;
    [SerializeField] Material materiauEteint;

    [Header("Rythme")]
    [SerializeField] Vector2 pauseEntreCrises = new Vector2(2f, 9f);
    [SerializeField] Vector2 nombreDeClignotements = new Vector2(2, 7);
    [SerializeField] Vector2 dureeClignotement = new Vector2(0.03f, 0.15f);

    float intensiteNormale;

    void Awake()
    {
        if (lumiere != null)
            intensiteNormale = lumiere.intensity;
    }

    void OnEnable()
    {
        StartCoroutine(Boucle());
    }

    IEnumerator Boucle()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(pauseEntreCrises.x, pauseEntreCrises.y));

            int n = Random.Range((int)nombreDeClignotements.x, (int)nombreDeClignotements.y + 1);
            for (int i = 0; i < n; i++)
            {
                Allumer(false);
                yield return new WaitForSeconds(Random.Range(dureeClignotement.x, dureeClignotement.y));
                Allumer(true);
                yield return new WaitForSeconds(Random.Range(dureeClignotement.x, dureeClignotement.y * 2f));
            }
        }
    }

    void Allumer(bool allume)
    {
        if (lumiere != null)
            lumiere.intensity = allume ? intensiteNormale : intensiteNormale * 0.08f;

        if (panneaux == null)
            return;

        foreach (var p in panneaux)
            if (p != null)
                p.sharedMaterial = allume ? materiauAllume : materiauEteint;
    }

    void OnDisable()
    {
        Allumer(true);
    }
}
