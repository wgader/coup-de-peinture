using UnityEngine;

public class ApparitionBots : MonoBehaviour
{
    public GameObject modeleBot;
    public GestionPartie gestion;
    public Grille grille;
    public Peintre joueur;
    public float delai = 4f;

    Peintre[] bots;
    float[] attente;

    void Start()
    {
        bots = new Peintre[grille.materielsZone.Length];
        attente = new float[grille.materielsZone.Length];
    }

    void Update()
    {
        if (gestion.partieTerminee)
        {
            return;
        }

        for (int i = 1; i < bots.Length; i++)
        {
            if (bots[i] != null && bots[i].vivant)
            {
                continue;
            }

            attente[i] = attente[i] - Time.deltaTime;
            if (attente[i] <= 0f)
            {
                Apparaitre(i);
                attente[i] = delai;
            }
        }
    }

    void Apparaitre(int numero)
    {
        Case place = grille.PlaceLibre(joueur.transform.position, 8f);
        GameObject objet = Instantiate(modeleBot, place.transform.position + Vector3.up * 0.8f, Quaternion.identity);

        Peintre peintre = objet.GetComponent<Peintre>();
        peintre.numero = numero;
        peintre.grille = grille;
        peintre.gestion = gestion;
        grille.peintres[numero] = peintre;
        grille.Donner(numero, place);
        bots[numero] = peintre;

        Bot bot = objet.GetComponent<Bot>();
        bot.joueur = joueur;
        bot.porteeAttaque = Random.Range(5f, 9f);
        bot.traceMax = Random.Range(12, 20);

        foreach (Renderer r in objet.GetComponentsInChildren<Renderer>())
        {
            if (r.name == "Chapeau" || r.name == "Cylindre" || r.name == "Repere")
            {
                r.sharedMaterial = grille.materielsZone[numero];
            }
        }
    }
}
