using System.Collections.Generic;
using UnityEngine;

public class Peintre : MonoBehaviour
{
    public int numero;
    public Grille grille;
    public GestionPartie gestion;
    public bool estAuSol;
    public bool vivant = true;

    public List<Case> trace = new List<Case>();

    Case derniere;

    void Start()
    {
        grille.peintres[numero] = this;

        if (numero == 0)
        {
            grille.Donner(0, grille.CaseLaPlusProche(transform.position));
        }
    }

    void Update()
    {
        if (gestion.partieTerminee || vivant == false)
        {
            return;
        }

        Vector3 pieds = transform.position + Vector3.down * 0.56f;
        Collider[] dessous = Physics.OverlapBox(pieds, new Vector3(0.38f, 0.05f, 0.38f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);

        estAuSol = false;
        foreach (Collider touche in dessous)
        {
            if (touche.gameObject != gameObject)
            {
                estAuSol = true;
            }
        }

        Case ici = Case.LaPlusProche(dessous, transform.position);
        if (ici == null || ici == derniere)
        {
            return;
        }

        if (derniere != null)
        {
            int dx = ici.colonne - derniere.colonne;
            int dz = ici.ligne - derniere.ligne;
            int pas = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dz));
            if (pas > 1 && pas < 8)
            {
                for (int i = 1; i < pas; i++)
                {
                    int x = derniere.colonne + Mathf.RoundToInt(dx * i / (float)pas);
                    int z = derniere.ligne + Mathf.RoundToInt(dz * i / (float)pas);
                    Marcher(grille.Obtenir(x, z));
                }
            }
        }

        derniere = ici;
        Marcher(ici);
    }

    void Marcher(Case ici)
    {
        if (ici == null || vivant == false)
        {
            return;
        }

        if (ici.trace >= 0 && ici.trace != numero)
        {
            grille.Couper(ici.trace, this);
        }

        if (ici.proprietaire == numero)
        {
            if (trace.Count > 0)
            {
                int gagnees = grille.Fermer(this);
                if (numero == 0)
                {
                    gestion.Bonus(gagnees);
                }
            }
            return;
        }

        if (ici.trace != numero)
        {
            ici.Marquer(numero);
            trace.Add(ici);
        }
    }

    public void Mourir(Peintre tueur)
    {
        if (vivant == false || gestion.partieTerminee)
        {
            return;
        }

        grille.EffacerTrace(this);
        derniere = null;

        if (numero == 0)
        {
            if (tueur != null)
            {
                gestion.Annoncer(gestion.noms[tueur.numero] + " t'a coupé ! -1 vie");
            }
            else
            {
                gestion.Annoncer("Aïe ! -1 vie");
            }
            gestion.PerdreVie();
            GetComponent<Joueur>().Reapparaitre();
            return;
        }

        vivant = false;
        if (tueur != null && tueur.numero == 0)
        {
            gestion.eliminations = gestion.eliminations + 1;
        }
        if (tueur != null && tueur.numero != 0)
        {
            gestion.Annoncer(gestion.noms[tueur.numero] + " a coupé " + gestion.noms[numero] + " !");
        }
        else
        {
            gestion.Annoncer(gestion.noms[numero] + " éliminé !");
        }
        grille.Liberer(numero);
        gestion.Jouer(gestion.sonElimination);
        GetComponent<Bot>().Exploser();
    }
}
