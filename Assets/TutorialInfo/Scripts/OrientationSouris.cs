using UnityEngine;

/// <summary>
/// Gère l'orientation de la vue à la souris (style FPS).
/// - Mouvement horizontal : fait tourner le corps du User (axe Y).
/// - Mouvement vertical : incline la caméra (axe X), limitée pour éviter le retournement.
/// À placer sur la Main Camera, enfant de User.
/// </summary>
public class OrientationSouris : MonoBehaviour
{
    // ---------------------------------------------------------------
    // PARAMÈTRES MODIFIABLES DANS L'INSPECTOR
    // ---------------------------------------------------------------
    [Header("Références")]
    [Tooltip("Le corps du joueur (objet User, parent de la caméra)")]
    public Transform corpsUser;

    [Header("Réglages")]
    [Tooltip("Sensibilité de la souris")]
    public float sensibilite = 2f;

    [Tooltip("Angle maximal de regard vers le haut / le bas (en degrés)")]
    public float angleMax = 80f;

    // ---------------------------------------------------------------
    // VARIABLES INTERNES
    // ---------------------------------------------------------------
    private float rotationVerticale = 0f; // angle actuel haut/bas

    // ---------------------------------------------------------------
    // INITIALISATION
    // ---------------------------------------------------------------
    void Start()
    {
        // Si on a oublié de remplir la référence, on prend le parent
        if (corpsUser == null)
            corpsUser = transform.parent;

        VerrouillerCurseur(true);
    }

    // ---------------------------------------------------------------
    // BOUCLE PRINCIPALE
    // ---------------------------------------------------------------
    void Update()
    {
        GererCurseur();

        // On ne tourne que si le curseur est verrouillé
        if (Cursor.lockState == CursorLockMode.Locked)
            Tourner();
    }

    // ---------------------------------------------------------------
    // 1) ROTATION SELON LES MOUVEMENTS DE LA SOURIS
    // ---------------------------------------------------------------
    private void Tourner()
    {
        // Mouvement de la souris depuis la dernière frame
        float sourisX = Input.GetAxis("Mouse X") * sensibilite;
        float sourisY = Input.GetAxis("Mouse Y") * sensibilite;

        // Haut / bas : on incline la caméra, en limitant l'angle
        rotationVerticale -= sourisY;
        rotationVerticale = Mathf.Clamp(rotationVerticale, -angleMax, angleMax);
        transform.localRotation = Quaternion.Euler(rotationVerticale, 0f, 0f);

        // Gauche / droite : on tourne tout le corps du User
        corpsUser.Rotate(Vector3.up * sourisX);
    }

    // ---------------------------------------------------------------
    // 2) GESTION DU CURSEUR (Échap pour libérer, clic pour reprendre)
    // ---------------------------------------------------------------
    private void GererCurseur()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            VerrouillerCurseur(false);

        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            VerrouillerCurseur(true);
    }

    private void VerrouillerCurseur(bool verrouiller)
    {
        Cursor.lockState = verrouiller ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !verrouiller;
    }
}