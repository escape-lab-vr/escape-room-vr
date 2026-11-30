// HaptiqueManettes.cs
// Rôle : environnement et systèmes (Brunel)
// Fait vibrer les deux manettes du casque (explosion, porte qui s'ouvre…).
//   HaptiqueManettes.Vibrer(0.8f, 0.5f) : amplitude de 0 à 1, durée en secondes.
// La vibration quand on attrape un objet existe déjà dans les interacteurs du XR Origin (Starter Assets).
// Emplacement : Assets/_Project/Scripts/Environnement/HaptiqueManettes.cs

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public static class HaptiqueManettes
{
    static readonly List<InputDevice> manettes = new List<InputDevice>();

    public static void Vibrer(float amplitude, float duree)
    {
        manettes.Clear();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, manettes);
        foreach (var m in manettes)
        {
            HapticCapabilities capacites;
            if (m.TryGetHapticCapabilities(out capacites) && capacites.supportsImpulse)
                m.SendHapticImpulse(0u, Mathf.Clamp01(amplitude), Mathf.Max(0.01f, duree));
        }
    }
}
