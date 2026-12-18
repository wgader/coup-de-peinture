using UnityEngine;

public class Goutte : MonoBehaviour
{
    public float rayon = 0.8f;
    public GameObject eclaboussure;

    bool aTouche;

    void OnCollisionEnter(Collision contact)
    {
        if (aTouche)
        {
            return;
        }

        aTouche = true;

        Collider[] proches = Physics.OverlapSphere(transform.position, rayon);
        foreach (Collider proche in proches)
        {
            Case touchee = proche.GetComponent<Case>();
            if (touchee != null)
            {
                touchee.Prendre(-1);
            }
        }

        if (GestionPartie.instance != null && GestionPartie.instance.partieTerminee == false)
        {
            GestionPartie.instance.Jouer(GestionPartie.instance.sonGoutte, 0.35f);
        }

        if (eclaboussure != null)
        {
            GameObject effet = Instantiate(eclaboussure, transform.position, Quaternion.identity);
            Destroy(effet, 2f);
        }

        Destroy(gameObject);
    }
}
