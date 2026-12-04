using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Joueur de test à la première personne (clavier + souris), sans casque ni manettes.
/// Au démarrage, il désactive le rig VR de la scène. Uniquement pour tester dans l'éditeur :
/// pour le rendu final, désactiver cet objet (ou le supprimer) et garder le rig VR.
/// Commandes : ZQSD / flèches pour marcher, Maj pour courir, souris pour regarder,
/// Échap pour libérer la souris, clic gauche pour la reprendre.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class JoueurClavierSouris : MonoBehaviour
{
    [SerializeField] GameObject rigVR;
    [SerializeField] Transform tete;
    [SerializeField] float vitesse = 2.2f;
    [SerializeField] float vitesseCourse = 4.5f;
    [SerializeField] float sensibilite = 0.12f;

    CharacterController controleur;
    float tangage;
    float vitesseVerticale;

    void Awake()
    {
        controleur = GetComponent<CharacterController>();
        if (rigVR != null) rigVR.SetActive(false);
    }

    void OnEnable()
    {
        Verrouiller(true);
    }

    void OnDisable()
    {
        Verrouiller(false);
    }

    void Update()
    {
        var clavier = Keyboard.current;
        var souris = Mouse.current;
        if (clavier == null || souris == null) return;

        if (clavier.escapeKey.wasPressedThisFrame) Verrouiller(false);
        if (souris.leftButton.wasPressedThisFrame) Verrouiller(true);

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = souris.delta.ReadValue() * sensibilite;
            transform.Rotate(0f, delta.x, 0f);
            tangage = Mathf.Clamp(tangage - delta.y, -85f, 85f);
            if (tete != null) tete.localRotation = Quaternion.Euler(tangage, 0f, 0f);
        }

        // Les touches sont des positions physiques : W = Z et A = Q sur un clavier AZERTY
        Vector2 entree = Vector2.zero;
        if (clavier.wKey.isPressed || clavier.upArrowKey.isPressed) entree.y += 1;
        if (clavier.sKey.isPressed || clavier.downArrowKey.isPressed) entree.y -= 1;
        if (clavier.dKey.isPressed || clavier.rightArrowKey.isPressed) entree.x += 1;
        if (clavier.aKey.isPressed || clavier.leftArrowKey.isPressed) entree.x -= 1;
        entree = Vector2.ClampMagnitude(entree, 1f);

        float v = clavier.leftShiftKey.isPressed ? vitesseCourse : vitesse;
        Vector3 deplacement = (transform.right * entree.x + transform.forward * entree.y) * v;

        vitesseVerticale = controleur.isGrounded ? -1f : vitesseVerticale - 9.81f * Time.deltaTime;
        deplacement.y = vitesseVerticale;

        controleur.Move(deplacement * Time.deltaTime);
    }

    static void Verrouiller(bool oui)
    {
        Cursor.lockState = oui ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !oui;
    }
}
