using UnityEngine;

public class Joueur : MonoBehaviour
{
    public float vitesse = 7f;
    public float forceSaut = 7f;
    public float vitesseRotation = 15f;
    public float dureeClignote = 1.5f;
    public float multiplicateurTurbo = 1.6f;

    public Transform rouleau;
    public float vitesseRouleau = 600f;

    Rigidbody corps;
    Peintre peintre;
    Renderer[] morceaux;
    Vector3 depart;
    float clignote;
    float sonne;
    float turbo;

    void Start()
    {
        corps = GetComponent<Rigidbody>();
        peintre = GetComponent<Peintre>();
        morceaux = GetComponentsInChildren<Renderer>();
        depart = transform.position;
    }

    void Update()
    {
        if (peintre.gestion.partieTerminee)
        {
            corps.linearVelocity = Vector3.zero;
            return;
        }

        if (clignote > 0f)
        {
            clignote = clignote - Time.deltaTime;
            bool visible = clignote <= 0f || Mathf.FloorToInt(clignote * 10f) % 2 == 0;
            foreach (Renderer r in morceaux)
            {
                r.enabled = visible;
            }
        }

        if (turbo > 0f)
        {
            turbo = turbo - Time.deltaTime;
        }

        if (sonne > 0f)
        {
            sonne = sonne - Time.deltaTime;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal = horizontal - 1f;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            horizontal = horizontal + 1f;
        }
        if (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            vertical = vertical + 1f;
        }
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            vertical = vertical - 1f;
        }

        Vector2 entree = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        horizontal = entree.x;
        vertical = entree.y;

        float vitesseActuelle = vitesse;
        if (turbo > 0f)
        {
            vitesseActuelle = vitesse * multiplicateurTurbo;
        }

        Vector3 mouvement = corps.linearVelocity;
        mouvement.x = horizontal * vitesseActuelle;
        mouvement.z = vertical * vitesseActuelle;
        corps.linearVelocity = mouvement;

        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        if (horizontal != 0f || vertical != 0f)
        {
            Quaternion voulue = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, voulue, vitesseRotation * Time.deltaTime);

            if (rouleau != null)
            {
                rouleau.Rotate(vitesseRouleau * direction.magnitude * Time.deltaTime, 0f, 0f);
            }
        }

        if (Input.GetButtonDown("Jump") && peintre.estAuSol)
        {
            corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            peintre.gestion.Jouer(peintre.gestion.sonSaut, 0.7f);
        }
    }

    public void Turbo(float duree)
    {
        turbo = duree;
        peintre.gestion.Jouer(peintre.gestion.sonTurbo);
        peintre.gestion.Annoncer("Turbo !");
    }

    public void Reapparaitre()
    {
        Grille grille = peintre.grille;
        Case maison = grille.CaseDuPeintre(0, depart);
        if (maison == null)
        {
            maison = grille.CaseLaPlusProche(depart);
            grille.Donner(0, maison);
        }

        Vector3 position = maison.transform.position + Vector3.up * 0.8f;
        corps.position = position;
        transform.position = position;
        corps.linearVelocity = Vector3.zero;
        clignote = dureeClignote;
        sonne = 0.4f;
    }

    void OnCollisionEnter(Collision contact)
    {
        Bot bot = contact.collider.GetComponent<Bot>();
        if (bot == null || peintre.gestion.partieTerminee)
        {
            return;
        }

        if (transform.position.y > bot.transform.position.y + 0.6f)
        {
            bot.GetComponent<Peintre>().Mourir(peintre);
            peintre.gestion.Jouer(peintre.gestion.sonSaut, 0.7f);
            Vector3 rebond = corps.linearVelocity;
            rebond.y = forceSaut;
            corps.linearVelocity = rebond;
            return;
        }

        Peintre autre = bot.GetComponent<Peintre>();
        if (autre.trace.Count > 0)
        {
            autre.Mourir(peintre);
        }
    }

    void OnTriggerEnter(Collider autre)
    {
        if (peintre.gestion.partieTerminee)
        {
            return;
        }

        if (autre.CompareTag("Vide"))
        {
            peintre.Mourir(null);
        }
    }
}
