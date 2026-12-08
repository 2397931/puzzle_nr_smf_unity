using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource sourceAudio;
    public AudioClip sonBip;

    public AudioSource sourceRadio;

    public float pauseEntreBips = 0.001f;
    public float vitesseVolume = 0.5f;

    [Range(1, 5)]
    public int nombreBips = 5;

    [Range(0, 3)]
    public int chiffresTrouves = 0;

    public bool testerSon;

    private bool sonEnCours = false;
    private float volumeRadio = 0.2f;

    void Update()
    {
        // Tester le bouton arcade
        if (testerSon)
        {
            testerSon = false;
            JouerBips(nombreBips);
        }

        // Volume selon les chiffres trouvés
        if (chiffresTrouves == 0)
        {
            volumeRadio = 0.2f;
        }
        else if (chiffresTrouves == 1)
        {
            volumeRadio = 0.7f;
        }
        else if (chiffresTrouves == 2)
        {
            volumeRadio = 0.95f;
        }
        else if (chiffresTrouves == 3)
        {
            volumeRadio = 1f;
        }

        // Augmentation progressive du volume
        sourceRadio.volume = Mathf.MoveTowards(
            sourceRadio.volume,
            volumeRadio,
            vitesseVolume * Time.deltaTime
        );
    }

    public void JouerBips(int nombre)
    {
        // Démarrer la radio
        if (!sourceRadio.isPlaying)
        {
            sourceRadio.Play();
        }

        // Jouer les bips
        if (!sonEnCours)
        {
            StartCoroutine(SequenceBips(nombre));
        }
    }

    IEnumerator SequenceBips(int nombre)
    {
        sonEnCours = true;

        // Vitesse des bips selon la manche
        if (chiffresTrouves == 0)
        {
            pauseEntreBips = 0.001f;
            sourceAudio.pitch = 1f;
        }
        else if (chiffresTrouves == 1)
        {
            pauseEntreBips = 0.0005f;
            sourceAudio.pitch = 1.25f;
        }
        else
        {
            pauseEntreBips = 0f;
            sourceAudio.pitch = 1.5f;
        }

        // Jouer les bips
        for (int i = 0; i < nombre; i++)
        {
            sourceAudio.PlayOneShot(sonBip);

            yield return new WaitForSeconds(
                sonBip.length / sourceAudio.pitch
                + pauseEntreBips
            );
        }

        sonEnCours = false;
    }
}
