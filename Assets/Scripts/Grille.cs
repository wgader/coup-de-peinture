using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Grille : MonoBehaviour
{
    public GameObject modeleCase;
    public GestionPartie gestion;
    public int largeur = 40;
    public int profondeur = 40;
    public float ecart = 1f;

    public Material materielVide;
    public Material[] materielsZone;
    public Material[] materielsTrace;

    public int[] compte;
    public Peintre[] peintres;
    public int totalCases;

    Case[,] cases;
    float departX;
    float departZ;

    void Start()
    {
        compte = new int[materielsZone.Length];
        peintres = new Peintre[materielsZone.Length];
        cases = new Case[largeur, profondeur];

        departX = transform.position.x - (largeur - 1) * ecart / 2f;
        departZ = transform.position.z - (profondeur - 1) * ecart / 2f;

        for (int x = 0; x < largeur; x++)
        {
            for (int z = 0; z < profondeur; z++)
            {
                Vector3 position = new Vector3(departX + x * ecart, transform.position.y, departZ + z * ecart);

                RaycastHit[] touches = Physics.RaycastAll(position + Vector3.up * 20f, Vector3.down, 40f, ~0, QueryTriggerInteraction.Ignore);
                foreach (RaycastHit touche in touches)
                {
                    if (touche.collider.CompareTag("Bloc"))
                    {
                        position.y = Mathf.Max(position.y, touche.point.y + 0.2f);
                    }
                }

                GameObject objet = Instantiate(modeleCase, position, Quaternion.identity, transform);
                Case nouvelle = objet.GetComponent<Case>();
                nouvelle.grille = this;
                nouvelle.colonne = x;
                nouvelle.ligne = z;
                nouvelle.Afficher();
                cases[x, z] = nouvelle;
                totalCases = totalCases + 1;
            }
        }
    }

    void Update()
    {
        if (gestion != null && gestion.partieTerminee)
        {
            return;
        }

        for (int i = 0; i < peintres.Length; i++)
        {
            if (peintres[i] != null && peintres[i].vivant && compte[i] == 0)
            {
                peintres[i].Mourir(null);
            }
        }
    }

    public void ChangerCompte(int ancien, int nouveau)
    {
        if (ancien >= 0)
        {
            compte[ancien] = compte[ancien] - 1;
        }
        if (nouveau >= 0)
        {
            compte[nouveau] = compte[nouveau] + 1;
        }
    }

    public float Pourcentage(int numero)
    {
        if (totalCases == 0)
        {
            return 0f;
        }
        return compte[numero] * 100f / totalCases;
    }

    public int Fermer(Peintre peintre)
    {
        int numero = peintre.numero;
        int gagnees = 0;
        bool[,] prises = new bool[largeur, profondeur];

        foreach (Case c in peintre.trace)
        {
            prises[c.colonne, c.ligne] = true;
            if (c.trace == numero)
            {
                c.trace = -1;
            }
            if (c.proprietaire != numero)
            {
                gagnees = gagnees + 1;
            }
            c.Prendre(numero);
            c.Afficher();
        }
        peintre.trace.Clear();

        bool[,] dehors = new bool[largeur, profondeur];
        Queue<Vector2Int> aVisiter = new Queue<Vector2Int>();

        for (int x = 0; x < largeur; x++)
        {
            for (int z = 0; z < profondeur; z++)
            {
                bool auBord = x == 0 || z == 0 || x == largeur - 1 || z == profondeur - 1;
                if (auBord && cases[x, z].proprietaire != numero)
                {
                    dehors[x, z] = true;
                    aVisiter.Enqueue(new Vector2Int(x, z));
                }
            }
        }

        Vector2Int[] voisins =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
        };

        while (aVisiter.Count > 0)
        {
            Vector2Int ici = aVisiter.Dequeue();
            foreach (Vector2Int pas in voisins)
            {
                int vx = ici.x + pas.x;
                int vz = ici.y + pas.y;
                bool dansLaGrille = vx >= 0 && vx < largeur && vz >= 0 && vz < profondeur;
                if (dansLaGrille && dehors[vx, vz] == false && cases[vx, vz].proprietaire != numero)
                {
                    dehors[vx, vz] = true;
                    aVisiter.Enqueue(new Vector2Int(vx, vz));
                }
            }
        }

        for (int x = 0; x < largeur; x++)
        {
            for (int z = 0; z < profondeur; z++)
            {
                if (dehors[x, z] == false && cases[x, z].proprietaire != numero)
                {
                    cases[x, z].Prendre(numero);
                    prises[x, z] = true;
                    gagnees = gagnees + 1;
                }
            }
        }

        for (int i = 0; i < peintres.Length; i++)
        {
            Peintre autre = peintres[i];
            if (i == numero || autre == null || autre.vivant == false)
            {
                continue;
            }

            Case sous = CaseLaPlusProche(autre.transform.position);
            bool enferme = prises[sous.colonne, sous.ligne];
            foreach (Case c in autre.trace)
            {
                if (prises[c.colonne, c.ligne])
                {
                    enferme = true;
                }
            }

            if (enferme)
            {
                autre.Mourir(peintre);
            }
        }

        return gagnees;
    }

    public void Couper(int victime, Peintre tueur)
    {
        Peintre p = peintres[victime];
        if (p != null && p.vivant)
        {
            p.Mourir(tueur);
        }
    }

    public void EffacerTrace(Peintre peintre)
    {
        foreach (Case c in peintre.trace)
        {
            if (c.trace == peintre.numero)
            {
                c.Marquer(-1);
            }
        }
        peintre.trace.Clear();
    }

    public void Liberer(int numero)
    {
        foreach (Case c in cases)
        {
            if (c.proprietaire == numero)
            {
                c.Prendre(-1);
            }
        }
    }

    public void Donner(int numero, Case centre)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dz = -1; dz <= 1; dz++)
            {
                Case c = Obtenir(centre.colonne + dx, centre.ligne + dz);
                if (c != null)
                {
                    c.Prendre(numero);
                }
            }
        }
    }

    public Case Obtenir(int x, int z)
    {
        if (x < 0 || z < 0 || x >= largeur || z >= profondeur)
        {
            return null;
        }
        return cases[x, z];
    }

    public Case CaseLaPlusProche(Vector3 position)
    {
        int x = Mathf.Clamp(Mathf.RoundToInt((position.x - departX) / ecart), 0, largeur - 1);
        int z = Mathf.Clamp(Mathf.RoundToInt((position.z - departZ) / ecart), 0, profondeur - 1);
        return cases[x, z];
    }

    public Case CaseDuPeintre(int numero, Vector3 position)
    {
        Case meilleure = null;
        float meilleureDistance = 9999f;
        foreach (Case c in cases)
        {
            if (c.proprietaire != numero)
            {
                continue;
            }
            float d = (c.transform.position - position).sqrMagnitude;
            if (d < meilleureDistance)
            {
                meilleureDistance = d;
                meilleure = c;
            }
        }
        return meilleure;
    }

    public Case PlaceLibre(Vector3 aEviter, float distanceMin)
    {
        for (int essai = 0; essai < 80; essai++)
        {
            Case c = cases[Random.Range(2, largeur - 2), Random.Range(2, profondeur - 2)];
            if (Vector3.Distance(c.transform.position, aEviter) < distanceMin)
            {
                continue;
            }

            bool libre = true;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    Case voisine = cases[c.colonne + dx, c.ligne + dz];
                    if (voisine.proprietaire != -1 || voisine.trace != -1 || voisine.transform.position.y > 0.5f)
                    {
                        libre = false;
                    }
                }
            }

            if (libre)
            {
                return c;
            }
        }

        return cases[Random.Range(2, largeur - 2), Random.Range(2, profondeur - 2)];
    }

    public float DemiTaille()
    {
        return (largeur - 1) * ecart / 2f;
    }
}
