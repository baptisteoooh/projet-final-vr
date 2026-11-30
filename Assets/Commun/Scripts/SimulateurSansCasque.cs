using System.Collections;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Active le simulateur VR uniquement quand aucun casque n'est branché.
/// Le simulateur doit être un enfant désactivé de cet objet.
/// </summary>
public class SimulateurSansCasque : MonoBehaviour
{
    [SerializeField] GameObject simulateur;

    IEnumerator Start()
    {
        // On attend une frame pour laisser OpenXR démarrer
        yield return null;

        bool casqueBranche = XRSettings.isDeviceActive;
        if (simulateur != null)
            simulateur.SetActive(!casqueBranche);

        Debug.Log(casqueBranche ? "Casque VR détecté : simulateur désactivé." : "Aucun casque : simulateur VR activé.");
    }
}
