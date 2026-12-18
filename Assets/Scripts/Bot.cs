using System.Collections.Generic;
using UnityEngine;

public class Bot : MonoBehaviour
{
    public float vitesse = 5f;
    public float forceSaut = 7f;
    public float vitesseRotation = 10f;
    public float porteeAttaque = 7f;
    public int traceMax = 16;
    public float envieDeVoler = 0.5f;

    public Peintre joueur;
    public GameObject eclat;
    public Transform rouleau;

    Peintre moi;
    Rigidbody corps;
    List<Vector3> chemin = new List<Vector3>();
    float reflexion;
    float attenteSaut;
    float tempsSurPoint;
    bool attaque;

    void Start()
    {
        moi = GetComponent<Peintre>();
        corps = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (moi.gestion.partieTerminee)
        {
            corps.linearVelocity = Vector3.zero;
            return;
        }

        if (moi.vivant == false)
        {
            return;
        }

        if (transform.position.y < -4f)
        {
            moi.Mourir(null);
            return;
        }

        reflexion = reflexion - Time.deltaTime;
        if (reflexion <= 0f)
        {
            reflexion = 0.25f;
            Reflechir();
        }

        if (chemin.Count == 0)
        {
            corps.linearVelocity = new Vector3(0f, corps.linearVelocity.y, 0f);
            return;
        }

        tempsSurPoint = tempsSurPoint + Time.deltaTime;
        Vector3 vers = chemin[0] - transform.position;
        vers.y = 0f;
        if (vers.magnitude < 0.35f || tempsSurPoint > 4f)
        {
            chemin.RemoveAt(0);
            tempsSurPoint = 0f;
            return;
        }

        Vector3 direction = vers.normalized;
        Vector3 mouvement = corps.linearVelocity;
        mouvement.x = direction.x * vitesse;
        mouvement.z = direction.z * vitesse;
        corps.linearVelocity = mouvement;

        Quaternion voulue = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, voulue, vitesseRotation * Time.deltaTime);

        if (rouleau != null)
        {
            rouleau.Rotate(600f * Time.deltaTime, 0f, 0f);
        }

        attenteSaut = attenteSaut - Time.deltaTime;
        Vector3 basDuCorps = transform.position + Vector3.down * 0.3f;
        if (attenteSaut <= 0f && moi.estAuSol && Physics.Raycast(basDuCorps, direction, 0.7f, ~0, QueryTriggerInteraction.Ignore))
        {
            Vector3 saut = corps.linearVelocity;
            saut.y = forceSaut;
            corps.linearVelocity = saut;
            attenteSaut = 0.8f;
        }
    }

    void Reflechir()
    {
        Case proie = PlusProche(joueur != null && joueur.vivant ? joueur.trace : null);
        if (proie != null && Distance(proie) < porteeAttaque)
        {
            chemin.Clear();
            chemin.Add(proie.transform.position);
            tempsSurPoint = 0f;
            attaque = true;
            return;
        }

        if (attaque)
        {
            attaque = false;
            chemin.Clear();
        }

        if (moi.trace.Count > 0 && (moi.trace.Count >= traceMax || JoueurPresDeMaTrace()))
        {
            Rentrer();
            return;
        }

        if (chemin.Count == 0)
        {
            if (moi.trace.Count > 0)
            {
                Rentrer();
            }
            else
            {
                Planifier();
            }
        }
    }

    void Planifier()
    {
        Vector3 ici = transform.position;
        Vector3[] axes = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        Vector3 avant = axes[Random.Range(0, 4)];

        if (Random.value < envieDeVoler)
        {
            Case chezToi = moi.grille.CaseDuPeintre(0, ici);
            if (chezToi != null)
            {
                avant = Axe(chezToi.transform.position - ici);
            }
        }

        Vector3 cote = new Vector3(avant.z, 0f, -avant.x);
        if (Random.value < 0.5f)
        {
            cote = -cote;
        }

        Vector3 bord = ici;
        for (int i = 0; i < 30; i++)
        {
            Case c = moi.grille.CaseLaPlusProche(bord);
            if (c.proprietaire != moi.numero)
            {
                break;
            }
            bord = bord + avant;
        }

        int longueur = Random.Range(3, 8);
        int largeur = Random.Range(2, 6);

        chemin.Clear();
        tempsSurPoint = 0f;
        chemin.Add(Borner(bord + avant * longueur));
        chemin.Add(Borner(bord + avant * longueur + cote * largeur));
        chemin.Add(Borner(bord + cote * largeur));
    }

    void Rentrer()
    {
        Case maison = moi.grille.CaseDuPeintre(moi.numero, transform.position);
        chemin.Clear();
        if (maison != null)
        {
            chemin.Add(maison.transform.position);
        }
    }

    bool JoueurPresDeMaTrace()
    {
        if (joueur == null || joueur.vivant == false)
        {
            return false;
        }

        foreach (Case c in moi.trace)
        {
            Vector3 ecart = c.transform.position - joueur.transform.position;
            ecart.y = 0f;
            if (ecart.magnitude < 3.5f)
            {
                return true;
            }
        }
        return false;
    }

    Case PlusProche(List<Case> liste)
    {
        if (liste == null)
        {
            return null;
        }

        Case meilleure = null;
        foreach (Case c in liste)
        {
            if (meilleure == null || Distance(c) < Distance(meilleure))
            {
                meilleure = c;
            }
        }
        return meilleure;
    }

    float Distance(Case c)
    {
        Vector3 ecart = c.transform.position - transform.position;
        ecart.y = 0f;
        return ecart.magnitude;
    }

    Vector3 Axe(Vector3 v)
    {
        if (Mathf.Abs(v.x) > Mathf.Abs(v.z))
        {
            return new Vector3(Mathf.Sign(v.x), 0f, 0f);
        }
        return new Vector3(0f, 0f, Mathf.Sign(v.z));
    }

    Vector3 Borner(Vector3 p)
    {
        float demi = moi.grille.DemiTaille() - 0.5f;
        Vector3 centre = moi.grille.transform.position;
        p.x = Mathf.Clamp(p.x, centre.x - demi, centre.x + demi);
        p.z = Mathf.Clamp(p.z, centre.z - demi, centre.z + demi);
        return p;
    }

    public void Exploser()
    {
        Peintre p = GetComponent<Peintre>();
        if (eclat != null)
        {
            GameObject effet = Instantiate(eclat, transform.position, Quaternion.Euler(-90f, 0f, 0f));
            effet.GetComponent<ParticleSystemRenderer>().sharedMaterial = p.grille.materielsZone[p.numero];
            Destroy(effet, 2f);
        }

        Destroy(gameObject);
    }
}
