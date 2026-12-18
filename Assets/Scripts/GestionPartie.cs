using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestionPartie : MonoBehaviour
{
    public Grille grille;
    public int objectif = 50;
    public int vies = 3;
    public float tempsRestant = 150f;
    public bool partieTerminee;

    public string[] noms = { "Toi", "Bleu", "Vert", "Orange" };
    public Color[] couleurs;

    public Text texteProgres;
    public Text texteTemps;
    public Text texteFin;
    public Text texteBonus;
    public Text texteVies;
    public Text texteClassement;
    public Image barre;

    public GameObject ecranDebut;
    public GameObject ecranFin;
    public Text texteDetailFin;

    public int eliminations;
    public int meilleureBoucle;
    float tempsJoue;
    bool enAttente;

    static bool dejaLance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Remettre()
    {
        dejaLance = false;
    }

    public static GestionPartie instance;

    public AudioClip sonGagne;
    public AudioClip sonPerdu;
    public AudioClip sonBoucle;
    public AudioClip sonVie;
    public AudioClip sonSaut;
    public AudioClip sonElimination;
    public AudioClip sonTurbo;
    public AudioClip sonGoutte;
    public AudioClip sonClic;
    public AudioClip musique;
    public float volumeMusique = 0.3f;

    AudioSource hautParleur;
    AudioSource lecteurMusique;
    float tempsAnnonce;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        hautParleur = GetComponent<AudioSource>();
        if (hautParleur == null)
        {
            hautParleur = gameObject.AddComponent<AudioSource>();
        }

        if (musique != null)
        {
            lecteurMusique = gameObject.AddComponent<AudioSource>();
            lecteurMusique.clip = musique;
            lecteurMusique.loop = true;
            lecteurMusique.volume = volumeMusique;
            lecteurMusique.Play();
        }

        if (texteFin != null)
        {
            texteFin.text = "";
        }

        if (texteBonus != null)
        {
            texteBonus.text = "";
        }

        if (ecranFin != null)
        {
            ecranFin.SetActive(false);
        }

        if (ecranDebut != null)
        {
            enAttente = dejaLance == false;
            ecranDebut.SetActive(enAttente);
        }
        Time.timeScale = enAttente ? 0f : 1f;
    }

    public void Commencer()
    {
        if (enAttente == false)
        {
            return;
        }
        enAttente = false;
        dejaLance = true;
        Jouer(sonClic);
        ecranDebut.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Rejouer()
    {
        Jouer(sonClic);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quitter()
    {
        Application.Quit();
    }

    void Update()
    {
        if (enAttente)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                Commencer();
            }
            return;
        }

        if (partieTerminee && Input.GetKeyDown(KeyCode.R))
        {
            Rejouer();
            return;
        }

        if (partieTerminee)
        {
            return;
        }

        tempsJoue = tempsJoue + Time.deltaTime;
        tempsRestant = tempsRestant - Time.deltaTime;
        if (tempsRestant < 0f)
        {
            tempsRestant = 0f;
        }

        if (tempsAnnonce > 0f)
        {
            tempsAnnonce = tempsAnnonce - Time.deltaTime;
            if (tempsAnnonce <= 0f && texteBonus != null)
            {
                texteBonus.text = "";
            }
        }

        Afficher();

        if (Pourcentage() >= objectif)
        {
            Terminer("Gagné !\nTu as pris la moitié de l'île");
        }
        else if (tempsRestant <= 0f)
        {
            if (Rang() == 1)
            {
                Terminer("Gagné !\nTemps écoulé : tu as la plus grande zone");
            }
            else
            {
                Terminer("Perdu…\nTemps écoulé : tu finis " + Rang() + "e");
            }
        }
    }

    public void Bonus(int nombre)
    {
        if (nombre <= 0)
        {
            return;
        }

        Jouer(sonBoucle);
        Annoncer("Zone ! +" + nombre);
        if (nombre > meilleureBoucle)
        {
            meilleureBoucle = nombre;
        }
    }

    public void Annoncer(string message)
    {
        if (texteBonus != null && partieTerminee == false)
        {
            texteBonus.text = message;
            tempsAnnonce = 1.5f;
        }
    }

    public void PerdreVie()
    {
        if (partieTerminee)
        {
            return;
        }

        vies = vies - 1;
        Jouer(sonVie);
        Afficher();

        if (vies <= 0)
        {
            Terminer("Perdu…\nTu n'as plus de vies");
        }
    }

    int Pourcentage()
    {
        return Mathf.FloorToInt(grille.Pourcentage(0));
    }

    int Rang()
    {
        int rang = 1;
        for (int i = 1; i < grille.compte.Length; i++)
        {
            if (grille.compte[i] > grille.compte[0])
            {
                rang = rang + 1;
            }
        }
        return rang;
    }

    public void Terminer(string message)
    {
        if (partieTerminee)
        {
            return;
        }

        partieTerminee = true;

        if (lecteurMusique != null)
        {
            lecteurMusique.Stop();
        }

        if (message.StartsWith("Gagné"))
        {
            Jouer(sonGagne);
        }
        else
        {
            Jouer(sonPerdu);
        }

        if (texteBonus != null)
        {
            texteBonus.text = "";
        }

        string[] morceaux = message.Split('\n');
        bool gagne = message.StartsWith("Gagné");

        if (texteFin != null)
        {
            texteFin.text = morceaux[0];
            texteFin.color = gagne ? new Color(1f, 0.85f, 0.25f) : new Color(1f, 0.45f, 0.5f);
        }

        if (texteDetailFin != null)
        {
            int secondes = Mathf.FloorToInt(tempsJoue);
            string raison = morceaux.Length > 1 ? morceaux[1] : "";
            texteDetailFin.text = raison + "\n\n"
                + "Ta zone : " + Mathf.FloorToInt(grille.Pourcentage(0)) + " % de l'île (" + Rang() + "e)\n"
                + "Plus grosse boucle : " + meilleureBoucle + " cases\n"
                + "Bots éliminés : " + eliminations + "\n"
                + "Temps joué : " + secondes / 60 + ":" + (secondes % 60).ToString("00") + "\n\n"
                + ClassementSurDeuxLignes();
        }

        if (ecranFin != null)
        {
            ecranFin.SetActive(true);
        }
    }

    public void Jouer(AudioClip clip)
    {
        Jouer(clip, 1f);
    }

    public void Jouer(AudioClip clip, float volume)
    {
        if (hautParleur != null && clip != null)
        {
            hautParleur.PlayOneShot(clip, volume);
        }
    }

    void Afficher()
    {
        if (texteProgres != null)
        {
            texteProgres.text = Pourcentage() + " % / " + objectif + " %";
        }

        if (barre != null)
        {
            barre.fillAmount = Mathf.Clamp01(grille.Pourcentage(0) / objectif);
        }

        if (texteVies != null)
        {
            texteVies.text = "Vies : " + vies;
        }

        if (texteTemps != null)
        {
            int secondes = Mathf.CeilToInt(tempsRestant);
            texteTemps.text = secondes / 60 + ":" + (secondes % 60).ToString("00");
        }

        if (texteClassement != null)
        {
            texteClassement.text = Classement();
        }
    }

    string ClassementSurDeuxLignes()
    {
        string[] lignes = Classement().TrimEnd('\n').Split('\n');
        string texte = "";
        for (int i = 0; i < lignes.Length; i++)
        {
            texte = texte + lignes[i];
            if (i % 2 == 0 && i < lignes.Length - 1)
            {
                texte = texte + "      ";
            }
            else if (i < lignes.Length - 1)
            {
                texte = texte + "\n";
            }
        }
        return texte;
    }

    string Classement()
    {
        int nombre = grille.compte.Length;
        bool[] deja = new bool[nombre];
        string texte = "";

        for (int place = 1; place <= nombre; place++)
        {
            int meilleur = -1;
            for (int i = 0; i < nombre; i++)
            {
                if (deja[i] == false && (meilleur == -1 || grille.compte[i] > grille.compte[meilleur]))
                {
                    meilleur = i;
                }
            }
            deja[meilleur] = true;

            string couleur = ColorUtility.ToHtmlStringRGB(couleurs[meilleur]);
            int pourcent = Mathf.FloorToInt(grille.Pourcentage(meilleur));
            texte = texte + "<color=#" + couleur + ">" + place + ". " + noms[meilleur] + "  " + pourcent + " %</color>\n";
        }

        return texte;
    }
}
