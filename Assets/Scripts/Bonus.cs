using UnityEngine;

public class Bonus : MonoBehaviour
{
    public float duree = 4f;
    public float vitesseRotation = 120f;

    void Update()
    {
        transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider autre)
    {
        Joueur joueur = autre.GetComponent<Joueur>();
        if (joueur == null)
        {
            return;
        }

        joueur.Turbo(duree);
        Destroy(gameObject);
    }
}
