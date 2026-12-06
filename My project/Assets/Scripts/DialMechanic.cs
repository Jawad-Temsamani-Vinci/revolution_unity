using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// La logique du cadran : une aiguille tourne, et il faut appuyer sur la bonne flèche
// quand l'aiguille est dans la zone rouge. Une séquence = plusieurs flèches à la suite.
public class DialMechanic : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 120f;     // vitesse de l'aiguille (degrés par seconde)
    [SerializeField] float successZoneSize = 0.2f;   // taille de la zone (0.2 = 20 % du cercle)
    [SerializeField] int maxTurns = 3;               // nombre de tours/passages pour réussir un input

    public bool IsActive;            // vrai pendant une séquence
    public float CurrentAngle;       // angle de l'aiguille
    public float TargetStartAngle;   // angle où commence la zone rouge
    public float ZoneSize;           // copie de successZoneSize pour l'affichage
    public bool Succeeded;           // la dernière séquence a-t-elle été réussie ?
    public bool AllFirstTry;         // vrai si toutes les flèches ont été réussies au 1er tour
    public bool LastStepFirstTry;    // vrai si le dernier input a été réussi au 1er tour
    public int CurrentStep;          // numéro de la flèche en cours (0 = la première)
    public List<Key> Sequence = new List<Key>();   // les flèches à faire

    // Temps restant pour l'input en cours (en secondes et normalisé 0..1)
    public float RemainingTime => IsActive && rotationSpeed > 0f
        ? Mathf.Max(0f, (failAngle - angleTraveled) / rotationSpeed)
        : 0f;
    public float TimerNormalized => IsActive && failAngle > 0f
        ? Mathf.Clamp01(1f - angleTraveled / failAngle)
        : 0f;

    // Les "événements" : ils préviennent les autres scripts (affichage, combat)
    public event Action OnDialStarted;          // une séquence commence
    public event Action OnStepAdvanced;         // une flèche est réussie
    public event Action<bool> OnDialCompleted;  // la séquence est finie (true = réussie)

    float angleTraveled;        // angle parcouru depuis la dernière zone
    float firstPassFailAngle;   // fin du 1er passage sur la zone rouge
    float failAngle;            // si l'aiguille dépasse cet angle, la zone est ratée

    // Lance une nouvelle séquence de flèches
    public void StartSequence(List<Key> keys)
    {
        Sequence = keys;
        CurrentStep = 0;
        Succeeded = false;
        AllFirstTry = true;
        LastStepFirstTry = true;
        ZoneSize = successZoneSize;
        PickNextZone();
        IsActive = true;
        OnDialStarted?.Invoke();
    }

    void Update()
    {
        if (!IsActive) return;

        // 1) L'aiguille avance
        float delta = rotationSpeed * Time.deltaTime;
        CurrentAngle = (CurrentAngle + delta) % 360f;
        angleTraveled += delta;

        // 2) Le joueur appuie sur la flèche demandée
        Key touche = Sequence[CurrentStep];
        if (Keyboard.current[touche].wasPressedThisFrame)
        {
            // distance entre l'aiguille et le début de la zone
            float distance = (CurrentAngle - TargetStartAngle + 360f) % 360f;
            bool dansLaZone = distance <= successZoneSize * 360f;

            if (!dansLaZone)
            {
                Finish(false);                    // raté
            }
            else
            {
                bool firstTry = angleTraveled <= firstPassFailAngle;
                LastStepFirstTry = firstTry;
                if (!firstTry)
                {
                    AllFirstTry = false;          // réussi mais après plus d'un tour
                }

                CurrentStep += 1;
                if (CurrentStep >= Sequence.Count)
                {
                    Finish(true);                 // toutes les flèches sont réussies
                }
                else
                {
                    PickNextZone();               // flèche suivante
                    OnStepAdvanced?.Invoke();
                }
            }
            return;
        }

        // 3) L'aiguille a dépassé la zone sans qu'on appuie : raté
        if (angleTraveled > failAngle) Finish(false);
    }

    // Place la zone rouge au hasard, un peu plus loin devant l'aiguille
    void PickNextZone()
    {
        float zoneAngle = successZoneSize * 360f;
        float avance = UnityEngine.Random.Range(90f, 340f - zoneAngle);

        TargetStartAngle = (CurrentAngle + avance) % 360f;
        angleTraveled = 0f;
        firstPassFailAngle = avance + zoneAngle;
        failAngle = firstPassFailAngle + (Mathf.Max(1, maxTurns) - 1) * 360f;
    }

    void Finish(bool reussie)
    {
        IsActive = false;
        Succeeded = reussie;
        OnDialCompleted?.Invoke(reussie);
    }
}
