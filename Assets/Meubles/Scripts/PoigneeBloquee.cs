using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Poignée d'une porte qui ne mène nulle part : quand le joueur l'attrape,
/// elle s'abaisse, bloque, et la porte tremble un peu. Elle ne s'ouvre jamais.
/// </summary>
[RequireComponent(typeof(XRSimpleInteractable))]
public class PoigneeBloquee : MonoBehaviour
{
    [SerializeField] Transform poignee;
    [SerializeField] Transform porte;
    [SerializeField] float angleAbaisse = 35f;
    [SerializeField] AudioSource son;

    XRSimpleInteractable interactable;
    Quaternion rotationPoignee;
    Vector3 positionPorte;
    bool enCours;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (poignee != null) rotationPoignee = poignee.localRotation;
        if (porte != null) positionPorte = porte.localPosition;
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(QuandAttrapee);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(QuandAttrapee);
    }

    void QuandAttrapee(SelectEnterEventArgs args)
    {
        if (!enCours)
            StartCoroutine(Secouer());
    }

    IEnumerator Secouer()
    {
        enCours = true;
        if (son != null) son.Play();

        for (int i = 0; i < 3; i++)
        {
            yield return Tourner(0f, angleAbaisse, 0.08f);
            if (porte != null) porte.localPosition = positionPorte + new Vector3(0f, 0f, 0.006f);
            yield return new WaitForSeconds(0.05f);
            if (porte != null) porte.localPosition = positionPorte;
            yield return Tourner(angleAbaisse, angleAbaisse * 0.3f, 0.06f);
        }
        yield return Tourner(angleAbaisse * 0.3f, 0f, 0.15f);
        enCours = false;
    }

    IEnumerator Tourner(float de, float vers, float duree)
    {
        if (poignee == null) yield break;
        for (float t = 0f; t < duree; t += Time.deltaTime)
        {
            poignee.localRotation = rotationPoignee * Quaternion.Euler(0f, 0f, -Mathf.Lerp(de, vers, t / duree));
            yield return null;
        }
        poignee.localRotation = rotationPoignee * Quaternion.Euler(0f, 0f, -vers);
    }
}
