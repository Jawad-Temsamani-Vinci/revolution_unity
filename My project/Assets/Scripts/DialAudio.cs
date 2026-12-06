using UnityEngine;

public enum ComboPitchMode { Percussion, Melodique }

// Gère le sound design du QTE :
//   - chaque input réussi joue un son qui évolue à la suite (façon Pentakill / Karate Man)
//   - si tu mets plusieurs clips dans Combo Clips, chacun joue à son tour
//   - si tu ne mets qu'un seul clip : mode Percussion (idéal coup de poing avec musique) ou Mélodique
public class DialAudio : MonoBehaviour
{
    [SerializeField] DialMechanic mechanic;

    [Header("Sons de combo (1er, 2e, 3e... input d'affilée)")]
    [SerializeField] AudioClip[] comboClips;
    [SerializeField] ComboPitchMode pitchSiUnSeulClip = ComboPitchMode.Percussion;
    [SerializeField, Range(0f, 1f)] float comboVolume = 1f;

    [Header("Sons bonus / échec (optionnels)")]
    [SerializeField] AudioClip perfectClip;
    [SerializeField] AudioClip failClip;
    [SerializeField, Range(0f, 1f)] float effectVolume = 1f;

    [Header("Règles du combo")]
    [Tooltip("Si coché, le combo retombe au son 1 si tu prends plus d'un tour pour un input.")]
    [SerializeField] bool resetIfMultipleTurns = true;
    [Tooltip("Si coché, le combo repart au son 1 à chaque nouvelle séquence de 3 flèches.")]
    [SerializeField] bool resetAfterSequence = false;

    // Intervalles en demi-tons d'une gamme majeure pentatonique (do, ré, mi, sol, la, do aigu...)
    static readonly int[] PentatonicSemitones = { 0, 2, 4, 7, 9, 12, 14, 16, 19 };

    AudioSource[] sources;
    int nextSourceIndex;
    int comboIndex;

    void Awake()
    {
        if (mechanic == null) mechanic = GetComponent<DialMechanic>();
        CreateAudioPool(6);
    }

    void CreateAudioPool(int count)
    {
        sources = new AudioSource[count];
        for (int i = 0; i < count; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.hideFlags = HideFlags.HideInInspector;
            sources[i] = src;
        }
    }

    void OnEnable()
    {
        if (mechanic == null) return;
        mechanic.OnStepAdvanced += HandleStepHit;
        mechanic.OnDialCompleted += HandleSequenceCompleted;
    }

    void OnDisable()
    {
        if (mechanic == null) return;
        mechanic.OnStepAdvanced -= HandleStepHit;
        mechanic.OnDialCompleted -= HandleSequenceCompleted;
    }

    void HandleStepHit()
    {
        PlayComboStep();
    }

    void HandleSequenceCompleted(bool success)
    {
        if (!success)
        {
            comboIndex = 0;
            PlayClip(failClip, 1f, effectVolume);
            return;
        }

        PlayComboStep();

        if (mechanic.AllFirstTry && perfectClip != null)
        {
            PlayClip(perfectClip, 1f, effectVolume);
        }

        if (resetAfterSequence)
        {
            comboIndex = 0;
        }
    }

    void PlayComboStep()
    {
        if (comboClips == null || comboClips.Length == 0) return;

        if (resetIfMultipleTurns && !mechanic.LastStepFirstTry)
        {
            comboIndex = 0;
        }

        AudioClip clip;
        float pitch = 1f;
        float volume = comboVolume;

        if (comboClips.Length == 1)
        {
            clip = comboClips[0];
            if (pitchSiUnSeulClip == ComboPitchMode.Melodique)
            {
                int noteIndex = Mathf.Min(comboIndex, PentatonicSemitones.Length - 1);
                pitch = Mathf.Pow(2f, PentatonicSemitones[noteIndex] / 12f);
            }
            else
            {
                // Montée légère pour un coup de poing : garde de l'impact sans jurer avec la musique
                int step = Mathf.Min(comboIndex, 5);
                pitch = 0.96f + step * 0.06f;
                volume = comboVolume * Mathf.Lerp(0.75f, 1f, step / 2f);
            }
        }
        else
        {
            int clipIndex = Mathf.Min(comboIndex, comboClips.Length - 1);
            clip = comboClips[clipIndex];
        }

        PlayClip(clip, pitch, volume);
        comboIndex += 1;
    }

    void PlayClip(AudioClip clip, float pitch, float volume)
    {
        if (clip == null || sources == null || sources.Length == 0) return;

        AudioSource src = sources[nextSourceIndex];
        nextSourceIndex = (nextSourceIndex + 1) % sources.Length;
        src.pitch = pitch;
        src.PlayOneShot(clip, volume);
    }
}
