using UnityEngine;

public class Case : MonoBehaviour
{
    public int proprietaire = -1;
    public int trace = -1;

    public int colonne;
    public int ligne;
    public Grille grille;

    Renderer rendu;

    void Awake()
    {
        rendu = GetComponent<Renderer>();
    }

    public void Prendre(int nouveau)
    {
        if (proprietaire == nouveau)
        {
            return;
        }

        grille.ChangerCompte(proprietaire, nouveau);
        proprietaire = nouveau;
        Afficher();
    }

    public void Marquer(int numero)
    {
        trace = numero;
        Afficher();
    }

    public void Afficher()
    {
        if (trace >= 0)
        {
            rendu.sharedMaterial = grille.materielsTrace[trace];
        }
        else if (proprietaire >= 0)
        {
            rendu.sharedMaterial = grille.materielsZone[proprietaire];
        }
        else
        {
            rendu.sharedMaterial = grille.materielVide;
        }
    }

    public static Case LaPlusProche(Collider[] touches, Vector3 position)
    {
        Case meilleure = null;
        float meilleureDistance = 999f;

        foreach (Collider touche in touches)
        {
            Case c = touche.GetComponent<Case>();
            if (c == null)
            {
                continue;
            }

            Vector3 ecart = c.transform.position - position;
            ecart.y = 0f;
            if (ecart.magnitude < meilleureDistance)
            {
                meilleureDistance = ecart.magnitude;
                meilleure = c;
            }
        }

        return meilleure;
    }
}
