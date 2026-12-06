using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Lance des séquences de flèches au hasard, l'une après l'autre.
public class DialTester : MonoBehaviour
{
    [SerializeField] int sequenceLength = 3;                 // nombre de flèches par séquence
    [SerializeField] float delayBetweenSequences = 0.6f;     // pause entre deux séquences

    DialMechanic mechanic;

    void Start()
    {
        mechanic = GetComponent<DialMechanic>();
        mechanic.OnDialCompleted += SequenceFinie;
        Invoke("NouvelleSequence", 0.1f);   // première séquence juste après le démarrage
    }

    void SequenceFinie(bool reussie)
    {
        // On relance seulement si le cadran est encore actif (le niveau n'est pas fini)
        if (gameObject.activeInHierarchy) Invoke("NouvelleSequence", delayBetweenSequences);
    }

    void NouvelleSequence()
    {
        Key[] fleches = { Key.UpArrow, Key.DownArrow, Key.LeftArrow, Key.RightArrow };

        List<Key> sequence = new List<Key>();
        for (int i = 0; i < sequenceLength; i++)
        {
            sequence.Add(fleches[Random.Range(0, 4)]);
        }
        mechanic.StartSequence(sequence);
    }

    // Quand le cadran est désactivé (fin du niveau), on annule la séquence prévue
    void OnDisable()
    {
        CancelInvoke();
    }
}
