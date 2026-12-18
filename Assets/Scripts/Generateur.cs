using UnityEngine;

public class Generateur : MonoBehaviour
{
    public GameObject modele;
    public GestionPartie gestion;
    public float intervalle = 4f;
    public float intervalleMin = 2.5f;
    public float acceleration = 0.01f;
    public float demiTaille = 19.5f;
    public float hauteur = 14f;
    public float dureeDeVie = 6f;
    public bool auSol;

    float temps;

    void Update()
    {
        if (gestion != null && gestion.partieTerminee)
        {
            return;
        }

        temps = temps + Time.deltaTime;

        if (temps < intervalle)
        {
            return;
        }

        temps = 0f;
        intervalle = Mathf.Max(intervalleMin, intervalle - acceleration);

        Vector3 position = new Vector3(
            Random.Range(-demiTaille, demiTaille),
            hauteur,
            Random.Range(-demiTaille, demiTaille)
        );

        RaycastHit touche;
        if (auSol && Physics.Raycast(position, Vector3.down, out touche, 50f, ~0, QueryTriggerInteraction.Ignore))
        {
            position.y = touche.point.y + 0.7f;
        }

        GameObject objet = Instantiate(modele, position, Quaternion.identity);
        Destroy(objet, dureeDeVie);
    }
}
