
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using extOSC;

public class OscProcess : MonoBehaviour
{
    public OSCReceiver oscReceiver;
    public OSCTransmitter oscTransmitter;

    public FrequencyManager frequencyManager;
    public GameManager gameManager;
    public AudioManager audioManager;

    void Start()
    {
        oscReceiver.Bind("/frequence", RecevoirFrequence);
        oscReceiver.Bind("/couleur", RecevoirCouleur);
        oscReceiver.Bind("/rythme", RecevoirRythme);
        oscReceiver.Bind("/tours", RecevoirTours);
        oscReceiver.Bind("/chiffre", RecevoirChiffre);
        oscReceiver.Bind("/etape", RecevoirEtape);
        oscReceiver.Bind("/erreur", RecevoirErreur);
        oscReceiver.Bind("/code", RecevoirCode);
    }

    // POTENTIOMETRE
    void RecevoirFrequence(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        frequencyManager.frequence = valeur;
    }

    // COULEUR DU SIGNAL
    void RecevoirCouleur(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        frequencyManager.couleur = valeur;

        Debug.Log("Couleur recue : " + valeur);
    }

    // BOUTON ARCADE ET AUDIO
    void RecevoirRythme(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        audioManager.JouerBips(valeur);

        Debug.Log("Nombre de bips : " + valeur);
    }

    // ROTATION DE L'ENCODEUR
    void RecevoirTours(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        gameManager.compteTours = valeur;
    }

    // BONNE REPONSE
    void RecevoirChiffre(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        // Ignorer la valeur envoyee lors du redemarrage
        if (valeur == 0)
        {
            return;
        }

        if (gameManager.manche == 1)
        {
            gameManager.chiffre1Trouve = true;
        }

        if (gameManager.manche == 2)
        {
            gameManager.chiffre2Trouve = true;
        }

        if (gameManager.manche == 3)
        {
            gameManager.chiffre3Trouve = true;
        }

        audioManager.chiffresTrouves = gameManager.manche;

        Debug.Log("Chiffre trouve : " + valeur);
    }

    // CHANGEMENT DE MANCHE
    void RecevoirEtape(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        gameManager.manche = valeur;
    }

    // MAUVAISE REPONSE
    void RecevoirErreur(OSCMessage message)
    {
        gameManager.AfficherErreur();

        Debug.Log("Mauvaise reponse");
    }

    // FIN DU JEU
    void RecevoirCode(OSCMessage message)
    {
        int valeur = message.Values[0].IntValue;

        if (valeur == 523)
        {
            gameManager.jeuTermine = true;
            audioManager.chiffresTrouves = 3;
        }

        Debug.Log("Code final : " + valeur);
    }

    // RECOMMENCER LA PARTIE
    public void ReinitialiserArduino()
    {
        OSCMessage message = new OSCMessage("/restart");

        message.AddValue(OSCValue.Int(1));

        oscTransmitter.Send(message);

        Debug.Log("Redemarrage de la partie");
    }
}
