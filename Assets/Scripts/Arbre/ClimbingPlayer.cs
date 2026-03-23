using UnityEngine;
using TMPro;
using System.Collections;

public class ClimbingPlayer : MonoBehaviour
{
    public float reachTwoLegs = 6f;
    public float reachOneLegged = 3.5f;
    public float speed = 5f;
    public TMP_Text uiFeedback;

    private Vector3 targetPos;
    private bool isMoving = false;

    private Vector3 lastHoldPosition;

    void Start()
    {
        targetPos = transform.position;

        // On cherche la prise de départ (Tag: Prise1)
        GameObject startHold = GameObject.FindGameObjectWithTag("Prise1");

        if (startHold != null)
        {
            lastHoldPosition = startHold.transform.position;
            ShowFeedback("Prêt à grimper ! Vous êtes sur la première prise");
            // on place la caméra direct au niveau de la Prise1
            transform.position = new Vector3(transform.position.x, lastHoldPosition.y, transform.position.z);
            targetPos = transform.position;
        }
        else
        {
            Debug.LogError("Oubli : Aucune prise n'a le tag 'Prise1' pour commencer !");
            lastHoldPosition = transform.position;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ExecuteClimb();
        }

        if (isMoving)
        {
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * speed);
            if (Vector3.Distance(transform.position, targetPos) < 0.05f) isMoving = false;
        }
    }

    void ExecuteClimb()
    {
        Ray ray = GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            // On vérifie si c'est une prise (Standard, Départ ou FIN)
            if (hit.collider.CompareTag("Prise") || hit.collider.CompareTag("Prise1") || hit.collider.CompareTag("PriseFin"))
            {
                float dist = Vector3.Distance(lastHoldPosition, hit.point);
                float currentReach = GameSettings.IsOneLegged ? reachOneLegged : reachTwoLegs;



                if (dist <= currentReach)
                {
                    // Mouvement normal
                    targetPos = new Vector3(transform.position.x, hit.point.y, transform.position.z);
                    lastHoldPosition = hit.point;
                    isMoving = true;

                    // --- CONDITION DE VICTOIRE ---
                    if (hit.collider.CompareTag("PriseFin"))
                    {
                        ShowFeedback("Prise finale atteinte !");
                        TerminerLaQuete();
                    }
                }

                else
                {
                    ShowFeedback(GameSettings.IsOneLegged ? "Trop loin pour une jambe..." : "Impossible d'atteindre ça !");
                }
            }
        }
    }

    void TerminerLaQuete()
    {
        Debug.Log("Sommet atteint !");

        // On change le message de l'UI pour la victoire
        string messageVictoire = GameSettings.IsOneLegged
            ? "INCROYABLE ! Ascension réussie à une jambe !"
            : "Félicitations ! Vous avez réussi.";

        ShowFeedback(messageVictoire);

        ////////////////////////////////////////////////////////////
        ////// ici ajout des elements pour la suite du jeu /////////
        ////////////////////////////////////////////////////////////



    }





    void ShowFeedback(string msg)
    {
        if (uiFeedback != null)
        {
            StopAllCoroutines();
            StartCoroutine(MessageRoutine(msg));
        }
    }

    IEnumerator MessageRoutine(string msg)
    {
        uiFeedback.text = msg;
        uiFeedback.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        uiFeedback.gameObject.SetActive(false);
    }
}