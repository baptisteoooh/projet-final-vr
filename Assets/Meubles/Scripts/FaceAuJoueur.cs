using UnityEngine;

/// <summary>
/// Fait pivoter l'objet autour de l'axe vertical pour qu'il regarde toujours la caméra.
/// Sert pour les personnages en 2D (image découpée) : on ne les voit jamais de profil.
/// </summary>
public class FaceAuJoueur : MonoBehaviour
{
    Transform cameraJoueur;

    void LateUpdate()
    {
        if (cameraJoueur == null || !cameraJoueur.gameObject.activeInHierarchy)
        {
            var cam = Camera.main;
            if (cam == null) return;
            cameraJoueur = cam.transform;
        }

        Vector3 direction = cameraJoueur.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
