using UnityEngine;

public class SuivreJoueur : MonoBehaviour
{
    public Transform cible;
    public Vector3 decalage = new Vector3(0f, 12f, -8.5f);
    public float douceur = 5f;

    void LateUpdate()
    {
        if (cible == null)
        {
            return;
        }

        Vector3 voulu = cible.position + decalage;
        transform.position = Vector3.Lerp(transform.position, voulu, douceur * Time.deltaTime);
        transform.LookAt(cible);
    }
}
