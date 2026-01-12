using UnityEngine;

public class Pickup_object : Interactable
{
    [SerializeField] private int pickupID = 0;

    private void Start()
    {
        // Securite
        if (Object_manager.Instance == null)
            return;

        Debug.Assert(
            pickupID >= 0 && pickupID < Object_manager.Instance.objects.Count,
            "L'objet avec l'ID " + pickupID + " n'existe pas."
        );

        // Si deja recupere, on detruit le bouton
        if (Object_manager.Instance.objects[pickupID].collected)
        {
            Destroy(transform.parent.gameObject);
            // le parent est le bouton dans le Canvas
        }
    }

    public override void Interact()
    {
        Debug.Log("Object pickedup !");

        Object_manager.Instance.Collect(pickupID);

        // Detruire le bouton apres recuperation
        Destroy(transform.parent.gameObject);
    }
}
