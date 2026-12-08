
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public OscProcess oscProcess;

    public TMP_Text compteToursText;
    public TMP_Text mancheText;

    public TMP_Text chiffre1;
    public TMP_Text chiffre2;
    public TMP_Text chiffre3;

    public GameObject victoryPanel;
    public TMP_Text erreurText;

    public int compteTours;

    [Range(1, 3)]
    public int manche = 1;

    public bool chiffre1Trouve;
    public bool chiffre2Trouve;
    public bool chiffre3Trouve;

    public bool jeuTermine;
    public bool testerErreur;

    public float dureeErreur = 2f;

    private Coroutine coroutineErreur;
    private bool redemarrageEnCours = false;

    void Start()
    {
        erreurText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Afficher le nombre de crans
        compteToursText.text = compteTours.ToString();

        // Afficher la manche actuelle
        mancheText.text = "Manche " + manche + "/3";

        // Afficher les chiffres trouvés
        chiffre1.text = chiffre1Trouve ? "5" : "_";
        chiffre2.text = chiffre2Trouve ? "2" : "_";
        chiffre3.text = chiffre3Trouve ? "3" : "_";

        // Afficher l'écran de victoire
        victoryPanel.SetActive(jeuTermine);

        // Tester une mauvaise réponse
        if (testerErreur)
        {
            testerErreur = false;
            AfficherErreur();
        }
    }

    public void AfficherErreur()
    {
        compteTours = 0;

        if (coroutineErreur != null)
        {
            StopCoroutine(coroutineErreur);
        }

        coroutineErreur = StartCoroutine(MessageErreur());
    }

    IEnumerator MessageErreur()
    {
        erreurText.gameObject.SetActive(true);

        yield return new WaitForSeconds(dureeErreur);

        erreurText.gameObject.SetActive(false);
        coroutineErreur = null;
    }

    // Recommencer la partie
    public void Recommencer()
    {
        if (redemarrageEnCours)
        {
            return;
        }

        redemarrageEnCours = true;

        // Envoyer le message à Arduino
        oscProcess.ReinitialiserArduino();

        StartCoroutine(RedemarrerJeu());
    }

    IEnumerator RedemarrerJeu()
    {
        // Laisser le temps à Arduino de se réinitialiser
        yield return new WaitForSecondsRealtime(0.5f);

        // Recharger la scène Unity
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
