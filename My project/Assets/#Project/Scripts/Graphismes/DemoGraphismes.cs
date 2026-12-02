using UnityEngine;
using UnityEngine.InputSystem;   // le projet utilise le "nouvel" Input System

// Script de TEST uniquement (pas la vraie logique du jeu) :
// il montre les graphismes avec le clavier.
//   P / S / G / F  -> PERFECT / SUPER / GOOD / FAILED
public class DemoGraphismes : MonoBehaviour
{
    public PlayerVisual joueur;
    public BossVisual boss;
    public HealthBar vieBoss;
    public HealthBar vieJoueur;

    float pvBoss = 100;
    float pvJoueur = 100;

    void Update()
    {
        Keyboard clavier = Keyboard.current;

        if (clavier.pKey.wasPressedThisFrame) { joueur.ShowResult(Resultat.Perfect); FrapperBoss(20); }
        if (clavier.sKey.wasPressedThisFrame) { joueur.ShowResult(Resultat.Super);   FrapperBoss(10); }
        if (clavier.gKey.wasPressedThisFrame) { joueur.ShowResult(Resultat.Good);    FrapperBoss(5); }
        if (clavier.fKey.wasPressedThisFrame)
        {
            joueur.ShowResult(Resultat.Failed);
            pvJoueur -= 10;
            vieJoueur.SetHealth(pvJoueur, 100);
        }
    }

    void FrapperBoss(float degats)
    {
        pvBoss -= degats;
        vieBoss.SetHealth(pvBoss, 100);
        boss.TakeHit();
    }
}
