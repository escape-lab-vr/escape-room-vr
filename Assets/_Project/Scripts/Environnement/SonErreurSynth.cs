// SonErreurSynth.cs
// Rôle : environnement et systèmes (Brunel)
// Met le son d'erreur synthétique (deux bips graves) dans l'AudioSource du même objet, au lancement.
// Utilisé par Enigme3_Controleur : OrdreFiolesEnigme joue ce son quand l'ordre des fioles est faux.
// Emplacement : Assets/_Project/Scripts/Environnement/SonErreurSynth.cs

using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonErreurSynth : MonoBehaviour
{
    void Awake()
    {
        var source = GetComponent<AudioSource>();
        if (source.clip == null) source.clip = SonsSynthetiques.Erreur();
    }
}
