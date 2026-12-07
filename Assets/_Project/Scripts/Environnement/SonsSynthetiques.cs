// SonsSynthetiques.cs
// Rôle : environnement et systèmes (Brunel)
// Sons fabriqués par le code au lancement : explosion, verre brisé, toux, respiration, savon, papier, tissu, erreur.
// Aucun fichier audio à ajouter au projet.
// Emplacement : Assets/_Project/Scripts/Environnement/SonsSynthetiques.cs

using UnityEngine;

public static class SonsSynthetiques
{
    const int Freq = 44100;

    /// <summary>Explosion sourde : grondement grave + souffle qui retombe (2,5 s).</summary>
    public static AudioClip Explosion()
    {
        var rnd = new System.Random(7);
        int n = (int)(Freq * 2.5f);
        var d = new float[n];
        float bas = 0f, moyen = 0f, phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Freq;
            float bruit = (float)(rnd.NextDouble() * 2.0 - 1.0);
            bas += (bruit - bas) * 0.02f;      // filtre passe-bas : grondement
            moyen += (bruit - moyen) * 0.18f;  // souffle
            phase += 2f * Mathf.PI * Mathf.Lerp(65f, 28f, Mathf.Clamp01(t / 1.2f)) / Freq;
            float attaque = Mathf.Clamp01(t / 0.008f);
            float boum = Mathf.Sin(phase) * Mathf.Exp(-t * 2.2f);
            float souffle = moyen * Mathf.Exp(-t * 3.5f);
            float roule = bas * 6f * Mathf.Exp(-t * 1.4f);
            d[i] = Mathf.Clamp(attaque * (0.75f * boum + 0.45f * souffle + 0.6f * roule), -1f, 1f);
        }
        return Creer("Explosion_Synth", d);
    }

    /// <summary>Verre qui se brise et tombe : petits éclats aigus (1,2 s).</summary>
    public static AudioClip VerreBrise()
    {
        var rnd = new System.Random(11);
        int n = (int)(Freq * 1.2f);
        var d = new float[n];
        for (int k = 0; k < 14; k++)
        {
            int debut = (int)(Freq * (k == 0 ? 0f : (float)rnd.NextDouble() * 0.9f));
            float f = 2500f + (float)rnd.NextDouble() * 4000f, amp = k == 0 ? 0.8f : 0.15f + (float)rnd.NextDouble() * 0.3f;
            for (int i = 0; i < Freq / 8 && debut + i < n; i++)
            {
                float t = (float)i / Freq;
                float bruit = (float)(rnd.NextDouble() * 2.0 - 1.0);
                d[debut + i] += amp * Mathf.Exp(-t * 45f) * (0.6f * Mathf.Sin(2f * Mathf.PI * f * t) + 0.4f * bruit);
            }
        }
        for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(d[i], -1f, 1f);
        return Creer("Verre_Brise_Synth", d);
    }

    /// <summary>Quinte de toux : 2 ou 3 coups de toux rapprochés (environ 1,3 s).</summary>
    public static AudioClip Toux(int graine)
    {
        // Une toux = 2 ou 3 « coups » secs : attaque très rapide (fermeture puis ouverture brusque de la glotte),
        // bruit de gorge rauque + un peu de voix, puis une courte reprise d'air. Normalisée pour bien s'entendre.
        var rnd = new System.Random(graine);
        int coups = 2 + rnd.Next(2);
        int n = (int)(Freq * 1.6f);
        var d = new float[n];
        float debut = 0.02f;
        for (int c = 0; c < coups; c++)
        {
            float duree = 0.20f + (float)rnd.NextDouble() * 0.08f;
            float voix = 150f + (float)rnd.NextDouble() * 70f;
            float force = c == 0 ? 1f : 0.75f + 0.2f * (float)rnd.NextDouble();
            float lp = 0f, lp2 = 0f;
            int i0 = (int)(debut * Freq);
            for (int i = 0; i < duree * Freq && i0 + i < n; i++)
            {
                float t = (float)i / Freq;
                float env = Mathf.Clamp01(t / 0.004f) * Mathf.Exp(-t * 16f);           // « KHE » : très sec
                float bruit = (float)(rnd.NextDouble() * 2.0 - 1.0);
                lp += (bruit - lp) * 0.55f;                                             // bruit de gorge (médium)
                lp2 += (lp - lp2) * 0.08f;
                float gorge = lp - lp2;
                float rauque = Mathf.Sin(2f * Mathf.PI * voix * t) + 0.5f * Mathf.Sin(4f * Mathf.PI * voix * t);
                d[i0 + i] += force * env * (1.1f * gorge + 0.45f * rauque * (0.6f + 0.4f * bruit));
            }
            debut += duree + 0.05f + (float)rnd.NextDouble() * 0.07f;
        }
        // reprise d'air courte et douce après la quinte
        int r0 = (int)(debut * Freq);
        float lpI = 0f;
        for (int i = 0; i < 0.35f * Freq && r0 + i < n; i++)
        {
            float t = (float)i / Freq;
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.35f)) * 0.18f;
            lpI += ((float)(rnd.NextDouble() * 2.0 - 1.0) - lpI) * 0.2f;
            d[r0 + i] += env * lpI;
        }
        float crete = 0.0001f;
        for (int i = 0; i < n; i++) crete = Mathf.Max(crete, Mathf.Abs(d[i]));
        for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(d[i] * (0.95f / crete), -1f, 1f);
        return Creer("Toux_Synth_" + graine, d);
    }

    /// <summary>Respiration lourde (inspiration + expiration, 3 s), à jouer en boucle.</summary>
    public static AudioClip Respiration()
    {
        var rnd = new System.Random(5);
        int n = Freq * 3;
        var d = new float[n];
        float lp = 0f, lp2 = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Freq;
            float bruit = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp += (bruit - lp) * 0.08f;
            lp2 += (lp - lp2) * 0.08f;
            // inspiration de 0 à 1,2 s, expiration de 1,4 à 2,8 s
            float env = t < 1.2f ? Mathf.Sin(Mathf.PI * t / 1.2f) * 0.6f
                      : (t > 1.4f && t < 2.8f ? Mathf.Sin(Mathf.PI * (t - 1.4f) / 1.4f) : 0f);
            d[i] = Mathf.Clamp((lp - lp2) * 9f * env, -1f, 1f);
        }
        return Creer("Respiration_Synth", d);
    }

    /// <summary>« Pschit » court : distributeur de savon (0,35 s).</summary>
    public static AudioClip Pschit() => Souffle("Pschit_Synth", 0.35f, 0.55f, 18f, 21);

    /// <summary>Feuille de papier tirée du distributeur (0,5 s).</summary>
    public static AudioClip Papier()
    {
        var rnd = new System.Random(23);
        int n = (int)(Freq * 0.5f);
        var d = new float[n];
        float hp = 0f, prec = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Freq;
            float bruit = (float)(rnd.NextDouble() * 2.0 - 1.0);
            hp = 0.6f * (hp + bruit - prec);   // passe-haut : froissement
            prec = bruit;
            float crepite = rnd.NextDouble() < 0.02 ? 1f : 0.35f;
            float env = Mathf.Clamp01(t / 0.02f) * Mathf.Clamp01((0.5f - t) / 0.15f);
            d[i] = Mathf.Clamp(hp * crepite * env * 0.7f, -1f, 1f);
        }
        return Creer("Papier_Synth", d);
    }

    /// <summary>Frottement de tissu : on enfile la blouse ou on met les lunettes (0,4 s).</summary>
    public static AudioClip Frottement() => Souffle("Frottement_Synth", 0.4f, 0.25f, 9f, 31);

    /// <summary>Signal d'erreur : deux bips graves qui descendent (0,6 s), quand l'ordre des fioles est faux.</summary>
    public static AudioClip Erreur()
    {
        int n = (int)(Freq * 0.6f);
        var d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Freq;
            bool second = t >= 0.3f;
            float tb = second ? t - 0.3f : t;
            if (tb > 0.24f) continue;                       // petit silence entre les deux bips
            float f = second ? 196f : 262f;                 // sol puis do grave : « non »
            float env = Mathf.Clamp01(tb / 0.01f) * Mathf.Clamp01((0.24f - tb) / 0.03f);
            float onde = Mathf.Sin(2f * Mathf.PI * f * t) + 0.35f * Mathf.Sin(2f * Mathf.PI * 3f * f * t); // son de buzzer
            d[i] = Mathf.Clamp(0.45f * env * onde, -1f, 1f);
        }
        return Creer("Erreur_Synth", d);
    }

    static AudioClip Souffle(string nom, float duree, float coupure, float decroissance, int graine)
    {
        var rnd = new System.Random(graine);
        int n = (int)(Freq * duree);
        var d = new float[n];
        float lp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Freq;
            float bruit = (float)(rnd.NextDouble() * 2.0 - 1.0);
            lp += (bruit - lp) * coupure;
            float env = Mathf.Clamp01(t / 0.01f) * Mathf.Exp(-t * decroissance);
            d[i] = Mathf.Clamp(lp * env * 1.4f, -1f, 1f);
        }
        return Creer(nom, d);
    }

    static AudioClip Creer(string nom, float[] donnees)
    {
        var clip = AudioClip.Create(nom, donnees.Length, 1, Freq, false);
        clip.SetData(donnees, 0);
        return clip;
    }
}
