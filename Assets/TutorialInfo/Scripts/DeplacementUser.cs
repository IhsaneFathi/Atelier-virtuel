using UnityEngine;

/// <summary>
/// Gère les déplacements fluides de l'objet User au clavier (Z Q S D).
/// Nécessite un composant CharacterController sur le même objet.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class DeplacementUser : MonoBehaviour
{
    // ---------------------------------------------------------------
    // PARAMÈTRES MODIFIABLES DANS L'INSPECTOR
    // ---------------------------------------------------------------
    [Header("Déplacement")]
    [Tooltip("Vitesse maximale de marche (unités par seconde)")]
    public float vitesseMax = 5f;

    [Tooltip("Rapidité d'accélération (plus grand = démarrage plus vif)")]
    public float acceleration = 10f;

    [Tooltip("Rapidité de freinage quand on relâche les touches")]
    public float deceleration = 12f;

    [Header("Gravité")]
    public float gravite = -9.81f;

    // ---------------------------------------------------------------
    // VARIABLES INTERNES
    // ---------------------------------------------------------------
    private CharacterController controller; // référence au composant
    private Vector3 vitesseHorizontale;     // vitesse actuelle (lissée) sur le plan XZ
    private float vitesseVerticale;         // vitesse due à la gravité

    // ---------------------------------------------------------------
    // INITIALISATION
    // ---------------------------------------------------------------
    void Start()
    {
        // On récupère le CharacterController attaché à cet objet
        controller = GetComponent<CharacterController>();
    }

    // ---------------------------------------------------------------
    // BOUCLE PRINCIPALE (appelée à chaque frame)
    // ---------------------------------------------------------------
    void Update()
    {
        Vector2 direction = LireClavier();
        AppliquerDeplacement(direction);
        AppliquerGravite();
    }

    // ---------------------------------------------------------------
    // 1) LECTURE DES TOUCHES Z Q S D
    // Retourne un vecteur : x = gauche/droite, y = avant/arrière
    // ---------------------------------------------------------------
    private Vector2 LireClavier()
    {
        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.Z)) z += 1f; // avancer
        if (Input.GetKey(KeyCode.S)) z -= 1f; // reculer
        if (Input.GetKey(KeyCode.D)) x += 1f; // aller à droite
        if (Input.GetKey(KeyCode.Q)) x -= 1f; // aller à gauche

        Vector2 direction = new Vector2(x, z);

        // Normalisation : évite d'aller plus vite en diagonale (Z+D par exemple)
        return Vector2.ClampMagnitude(direction, 1f);
    }

    // ---------------------------------------------------------------
    // 2) DÉPLACEMENT FLUIDE (accélération / décélération progressives)
    // ---------------------------------------------------------------
    private void AppliquerDeplacement(Vector2 direction)
    {
        // Direction voulue dans le repère du User (il avance là où il regarde)
        Vector3 cible = (transform.right * direction.x + transform.forward * direction.y) * vitesseMax;

        // Si une touche est pressée on accélère, sinon on freine
        float taux = (direction.sqrMagnitude > 0.01f) ? acceleration : deceleration;

        // MoveTowards fait évoluer la vitesse progressivement vers la cible
        vitesseHorizontale = Vector3.MoveTowards(vitesseHorizontale, cible, taux * Time.deltaTime);

        // Application du déplacement horizontal
        controller.Move(vitesseHorizontale * Time.deltaTime);
    }

    // ---------------------------------------------------------------
    // 3) GRAVITÉ (le CharacterController n'en a pas par défaut)
    // ---------------------------------------------------------------
    private void AppliquerGravite()
    {
        // Au sol : petite valeur négative pour rester collé au sol
        if (controller.isGrounded && vitesseVerticale < 0f)
            vitesseVerticale = -2f;

        vitesseVerticale += gravite * Time.deltaTime;
        controller.Move(Vector3.up * vitesseVerticale * Time.deltaTime);
    }
}