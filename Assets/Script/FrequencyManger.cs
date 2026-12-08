using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FrequencyManager : MonoBehaviour
{
    public RectTransform needle;
    public TMP_Text frequencyText;

    public GameObject etatRouge;
    public GameObject etatJaune;
    public GameObject etatVert;

    public float minX = -400f;
    public float maxX = 400f;

    [Range(0, 1023)]
    public int frequence;

    [Range(0, 2)]
    public int couleur;

    void Update()
    {
        // Déplacement de l'aiguille
        float progression = frequence / 1023f;

        Vector2 position = needle.anchoredPosition;

        position.x = Mathf.Lerp(minX, maxX, progression);

        needle.anchoredPosition = position;

        // Affichage de la fréquence
        frequencyText.text = frequence.ToString();

        // Changement des couleurs
        etatRouge.SetActive(couleur == 0);
        etatJaune.SetActive(couleur == 1);
        etatVert.SetActive(couleur == 2);
    }
}

