// FinalExplosion.cs
// Rôle : gestion de projet et intégration (Allan)
// Explosion de fin de partie, pour surprendre le joueur :
//   - Game Over : le bâtiment gronde, puis une explosion souffle la salle juste devant le joueur
//                 (éclair, boule de feu, fumée, étincelles, débris), avant le voile de décontamination.
//   - Victoire  : quelques secondes après l'arrivée au point de rassemblement, le pavillon explose
//                 derrière le joueur (sortie de secours, toits des deux labos), puis brûle et fume.
// Tout est fabriqué au lancement (particules, sons, lumières) : rien à placer dans la scène.
// Le GameManager ajoute ce composant tout seul si la case « Final Explosions » est cochée.
// Confort VR : pas de secousse de la caméra ; l'impact passe par l'éclair, le son et les vibrations.
// Emplacement : Assets/_Project/Scripts/FinalExplosion.cs

using System.Collections;
using UnityEngine;

public class FinalExplosion : MonoBehaviour
{
    [Header("Game Over")]
    [Tooltip("Durée du grondement avant l'explosion (secondes).")]
    [SerializeField] private float rumbleSeconds = 2f;
    [Tooltip("Distance de l'explosion devant le joueur (mètres).")]
    [SerializeField] private float defeatDistance = 5f;
    [Tooltip("Taille de l'explosion du Game Over (1 = taille d'une pièce).")]
    [SerializeField] private float defeatScale = 2f;
    [Tooltip("Temps entre le boum et l'écran complètement blanc (secondes) : on voit la boule de feu arriver, pas la salle après.")]
    [SerializeField] private float defeatWatchSeconds = 1f;
    [Tooltip("Temps pendant lequel l'écran reste blanc, le temps que le voile de décontamination prenne le relais (secondes).")]
    [SerializeField] private float whiteHoldSeconds = 4.2f;

    [Header("Victoire")]
    [Tooltip("Délai entre l'arrivée au point de rassemblement et la première explosion (secondes).")]
    [SerializeField] private float victoryDelay = 2.5f;
    [Tooltip("Points d'explosion (monde) : sortie de secours, toit du labo 2, toit du labo 1.")]
    [SerializeField] private Vector3[] victoryPoints =
    {
        new Vector3(29f, 1.2f, 0.4f),
        new Vector3(29f, 3.4f, 5.7f),
        new Vector3(18f, 3.4f, 5.7f),
    };
    [Tooltip("Taille de chaque explosion (1 = taille d'une pièce).")]
    [SerializeField] private float[] victoryScales = { 1.5f, 3f, 2.6f };
    [Tooltip("Temps entre deux explosions de la chaîne (secondes).")]
    [SerializeField] private float chainInterval = 0.45f;
    [Tooltip("Durée du feu et de la fumée après les explosions (secondes).")]
    [SerializeField] private float fireSeconds = 40f;

    [Header("Matériau des particules (vide : repris du gaz de la scène)")]
    [SerializeField] private Material particleMaterial;

    private const float SoundSpeed = 343f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private Material smokeMaterial;
    private Material fireMaterial;
    private Material veilMaterial;
    private AudioClip boomClip;
    private AudioClip glassClip;
    private AudioClip rumbleClip;
    private Mesh debrisMesh;
    private bool played;

    private void Awake() // prépare les matériaux et les sons une seule fois
    {
        PrepareMaterials();

        boomClip = SonsSynthetiques.Explosion();
        glassClip = SonsSynthetiques.VerreBrise();
        rumbleClip = CreateRumble(rumbleSeconds + 1f);
        debrisMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
    }

    public void PlayDefeat(System.Action afterExplosion) // Game Over : grondement, explosion devant le joueur, puis la suite
    {
        if (played)
        {
            afterExplosion?.Invoke();
            return;
        }

        played = true;
        StartCoroutine(DefeatSequence(afterExplosion));
    }

    public void PlayVictory() // victoire : le pavillon explose derrière le joueur
    {
        if (played)
        {
            return;
        }

        played = true;
        StartCoroutine(VictorySequence());
    }

    [ContextMenu("Test : explosion de défaite")]
    private void TestDefeat() // test dans l'éditeur, en mode Play
    {
        played = false;
        PlayDefeat(null);
    }

    [ContextMenu("Test : explosion de victoire")]
    private void TestVictory() // test dans l'éditeur, en mode Play
    {
        played = false;
        PlayVictory();
    }

    private IEnumerator DefeatSequence(System.Action afterExplosion) // déroulé du Game Over
    {
        Transform head = GetHead();
        Vector3 center = GetPointInFront(head, defeatDistance);

        // 1. Le bâtiment gronde de plus en plus fort, les manettes tremblent
        PlaySound(rumbleClip, center, 0.9f, 1f, 0.3f, 30f);

        float elapsed = 0f;

        while (elapsed < rumbleSeconds)
        {
            float strength = elapsed / rumbleSeconds;

            HaptiqueManettes.Vibrer(0.15f + 0.45f * strength, 0.25f);
            yield return new WaitForSeconds(0.2f);
            elapsed += 0.2f;
        }

        // 2. L'explosion : éclair blanc, boum, boule de feu qui roule vers le joueur
        Vector3 towardPlayer = head != null ? head.position - center : Vector3.back;

        towardPlayer.y = 0f;
        towardPlayer.Normalize();

        StartCoroutine(DefeatVeil(head));
        SpawnBlast(center, defeatScale, towardPlayer);
        PlaySound(boomClip, center, 1f, 0.8f, 0.4f, 60f);
        PlaySound(glassClip, center, 0.8f, 1f, 0.6f, 30f);
        HaptiqueManettes.Vibrer(1f, 1.5f);

        yield return new WaitForSeconds(defeatWatchSeconds);

        // 3. L'écran est blanc : la suite habituelle (voile de décontamination, puis écran de défaite)
        afterExplosion?.Invoke();
    }

    private IEnumerator VictorySequence() // déroulé de la victoire
    {
        yield return new WaitForSeconds(victoryDelay);

        Transform head = GetHead();

        for (int i = 0; i < victoryPoints.Length; i++)
        {
            Vector3 point = victoryPoints[i];
            float scale = i < victoryScales.Length ? victoryScales[i] : 1.5f;

            StartCoroutine(DelayedBlast(point, scale, head));
            yield return new WaitForSeconds(chainInterval);
        }
    }

    private IEnumerator DelayedBlast(Vector3 point, float scale, Transform head) // une explosion de la chaîne, avec le son qui arrive en retard
    {
        Vector3 towardPlayer = Vector3.back;

        if (head != null)
        {
            towardPlayer = head.position - point;
            towardPlayer.y = 0f;
            towardPlayer.Normalize();
        }

        SpawnBlast(point, scale, towardPlayer);
        StartFire(point, scale);

        // Le son voyage moins vite que la lumière : on voit l'éclair, puis on entend le boum
        float distance = head != null ? Vector3.Distance(head.position, point) : 15f;

        yield return new WaitForSeconds(distance / SoundSpeed);

        PlaySound(boomClip, point, 1f, 0.7f, 1f, 120f);
        PlaySound(glassClip, point, 0.6f, 0.9f, 1f, 60f);
        HaptiqueManettes.Vibrer(Mathf.Clamp01(0.4f + 0.2f * scale), 0.8f);
    }

    // ------------------------------------------------------------------ EFFETS

    private void SpawnBlast(Vector3 center, float scale, Vector3 direction) // une explosion complète à un endroit
    {
        GameObject blast = new GameObject("Explosion_Finale");

        blast.transform.position = center;
        blast.transform.rotation = Quaternion.LookRotation(direction == Vector3.zero ? Vector3.forward : direction);

        if (fireMaterial != null && smokeMaterial != null)
        {
            CreateCoreFlash(blast.transform, scale);
            CreateFireball(blast.transform, scale);
            CreateSmoke(blast.transform, scale);
            CreateSparks(blast.transform, scale);
            CreateDebris(blast.transform, scale);
            CreateDustRing(blast.transform, scale);
        }

        StartCoroutine(FlashLight(blast.transform, 12f * scale, 14f * scale, 0.9f));
        Destroy(blast, 12f);
    }

    private void CreateCoreFlash(Transform parent, float scale) // cœur blanc très bref : l'instant de la détonation
    {
        ParticleSystem ps = CreateEmitter("Coeur", parent, fireMaterial, 0.3f);
        var main = ps.main;

        main.startLifetime = 0.25f;
        main.startSpeed = 0f;
        main.startSize = 5f * scale;
        main.startColor = new Color(1f, 0.95f, 0.85f, 1f);
        SetBurst(ps, 3);
        SetFade(ps, new Color(1f, 0.95f, 0.85f), new Color(1f, 0.55f, 0.15f), 1f);
        SetGrowth(ps, 0.6f, 1.4f);
        ps.Play();
    }

    private void CreateFireball(Transform parent, float scale) // boule de feu qui gonfle, roule et noircit
    {
        ParticleSystem ps = CreateEmitter("Boule_De_Feu", parent, smokeMaterial, 2f);
        var main = ps.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f * scale, 6f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(1.2f * scale, 2.4f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = -0.15f;   // l'air chaud monte
        SetBurst(ps, 60);

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.4f * scale;

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.dampen = 0.25f;   // la boule ralentit vite, comme une vraie onde de feu
        limit.limit = 0.5f;

        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = new ParticleSystem.MinMaxCurve(-1f, 1f);

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(1f, 0.92f, 0.6f), 0f),
                new GradientColorKey(new Color(1f, 0.55f, 0.12f), 0.18f),
                new GradientColorKey(new Color(0.75f, 0.2f, 0.05f), 0.4f),
                new GradientColorKey(new Color(0.18f, 0.14f, 0.12f), 0.7f),
                new GradientColorKey(new Color(0.08f, 0.08f, 0.08f), 1f),
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.95f, 0.45f),
                new GradientAlphaKey(0.6f, 0.75f),
                new GradientAlphaKey(0f, 1f),
            });
        SetGradient(ps, gradient);
        SetGrowth(ps, 0.5f, 2.2f);
        ps.Play();
    }

    private void CreateSmoke(Transform parent, float scale) // fumée noire épaisse qui monte après la boule de feu
    {
        ParticleSystem ps = CreateEmitter("Fumee", parent, smokeMaterial, 3f);
        var main = ps.main;

        main.startDelay = 0.3f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4f, 7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f * scale, 2.2f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(1.5f * scale, 3f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = -0.06f;
        SetBurst(ps, 30);

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.8f * scale;

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.dampen = 0.1f;
        limit.limit = 0.6f;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(0.25f, 0.2f, 0.18f), 0f), new GradientColorKey(new Color(0.12f, 0.12f, 0.12f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.75f, 0.12f), new GradientAlphaKey(0.45f, 0.6f), new GradientAlphaKey(0f, 1f) });
        SetGradient(ps, gradient);
        SetGrowth(ps, 0.6f, 2.5f);
        ps.Play();
    }

    private void CreateSparks(Transform parent, float scale) // étincelles qui partent dans tous les sens et retombent
    {
        ParticleSystem ps = CreateEmitter("Etincelles", parent, fireMaterial, 3f);
        var main = ps.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 2.2f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(7f * scale, 16f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.07f);
        main.startColor = new Color(1f, 0.75f, 0.3f, 1f);
        main.gravityModifier = 1f;
        SetBurst(ps, 70);

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.3f * scale;

        var collision = ps.collision;
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision3D;
        collision.quality = ParticleSystemCollisionQuality.Low;   // léger pour le Quest
        collision.bounce = 0.3f;
        collision.dampen = 0.4f;

        SetFade(ps, new Color(1f, 0.8f, 0.4f), new Color(0.9f, 0.2f, 0.05f), 1f);

        var particleRenderer = ps.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Stretch;   // traînées de lumière
        particleRenderer.velocityScale = 0.04f;
        particleRenderer.lengthScale = 1f;
        ps.Play();
    }

    private void CreateDebris(Transform parent, float scale) // morceaux de matériel projetés, qui rebondissent sur le sol
    {
        ParticleSystem ps = CreateEmitter("Debris", parent, smokeMaterial, 4f);
        var main = ps.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f * scale, 10f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.16f * scale);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.12f, 0.1f, 0.09f), new Color(0.35f, 0.32f, 0.3f));
        main.gravityModifier = 1f;
        main.startRotation3D = true;
        main.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        SetBurst(ps, 25);

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Hemisphere;
        shape.radius = 0.3f * scale;
        shape.rotation = new Vector3(-90f, 0f, 0f);   // projetés vers le haut et sur les côtés

        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.separateAxes = true;
        rotation.x = new ParticleSystem.MinMaxCurve(-6f, 6f);
        rotation.y = new ParticleSystem.MinMaxCurve(-6f, 6f);
        rotation.z = new ParticleSystem.MinMaxCurve(-6f, 6f);

        var collision = ps.collision;
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision3D;
        collision.quality = ParticleSystemCollisionQuality.Low;
        collision.bounce = 0.25f;
        collision.dampen = 0.5f;

        var particleRenderer = ps.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Mesh;
        particleRenderer.mesh = debrisMesh;
        particleRenderer.alignment = ParticleSystemRenderSpace.Local;
        ps.Play();
    }

    private void CreateDustRing(Transform parent, float scale) // onde de choc : anneau de poussière qui court au sol
    {
        ParticleSystem ps = CreateEmitter("Onde_De_Choc", parent, smokeMaterial, 2f);
        var main = ps.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(5f * scale, 8f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.6f * scale, 1.2f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        SetBurst(ps, 28);

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.5f * scale;
        shape.radiusThickness = 0f;
        shape.rotation = new Vector3(90f, 0f, 0f);   // à plat
        shape.position = new Vector3(0f, -parent.position.y + 0.15f, 0f);

        var limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.dampen = 0.2f;
        limit.limit = 0.4f;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(0.55f, 0.5f, 0.45f), 0f), new GradientColorKey(new Color(0.4f, 0.38f, 0.36f), 1f) },
            new[] { new GradientAlphaKey(0.5f, 0f), new GradientAlphaKey(0f, 1f) });
        SetGradient(ps, gradient);
        SetGrowth(ps, 0.7f, 2.5f);
        ps.Play();
    }

    private void StartFire(Vector3 center, float scale) // victoire : le pavillon continue de brûler et de fumer
    {
        if (fireMaterial == null || smokeMaterial == null)
        {
            return;
        }

        GameObject fire = new GameObject("Incendie");

        fire.transform.position = center;

        ParticleSystem flames = CreateEmitter("Flammes", fire.transform, fireMaterial, fireSeconds);
        var flamesMain = flames.main;

        flamesMain.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.2f);
        flamesMain.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
        flamesMain.startSize = new ParticleSystem.MinMaxCurve(0.6f * scale, 1.4f * scale);
        flamesMain.gravityModifier = -0.3f;

        var flamesEmission = flames.emission;
        flamesEmission.rateOverTime = 14f * scale;

        var flamesShape = flames.shape;
        flamesShape.shapeType = ParticleSystemShapeType.Box;
        flamesShape.scale = new Vector3(2f * scale, 0.3f, 1.5f * scale);
        flamesShape.rotation = new Vector3(-90f, 0f, 0f);

        SetFade(flames, new Color(1f, 0.7f, 0.25f), new Color(0.8f, 0.15f, 0.03f), 0.9f);
        SetGrowth(flames, 1f, 0.3f);
        flames.Play();

        ParticleSystem column = CreateEmitter("Colonne_De_Fumee", fire.transform, smokeMaterial, fireSeconds);
        var columnMain = column.main;

        columnMain.startLifetime = new ParticleSystem.MinMaxCurve(8f, 12f);
        columnMain.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3f);
        columnMain.startSize = new ParticleSystem.MinMaxCurve(2f * scale, 3.5f * scale);
        columnMain.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        columnMain.maxParticles = 120;   // limité pour le Quest

        var columnEmission = column.emission;
        columnEmission.rateOverTime = 4f * scale;

        var columnShape = column.shape;
        columnShape.shapeType = ParticleSystemShapeType.Cone;
        columnShape.angle = 12f;
        columnShape.radius = 0.8f * scale;
        columnShape.rotation = new Vector3(-90f, 0f, 0f);   // vers le ciel

        var wind = column.velocityOverLifetime;
        wind.enabled = true;
        wind.space = ParticleSystemSimulationSpace.World;
        wind.x = new ParticleSystem.MinMaxCurve(0.6f);   // un peu de vent : la colonne penche
        wind.y = new ParticleSystem.MinMaxCurve(0f);
        wind.z = new ParticleSystem.MinMaxCurve(0f);

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(0.2f, 0.17f, 0.15f), 0f), new GradientColorKey(new Color(0.3f, 0.3f, 0.3f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.7f, 0.1f), new GradientAlphaKey(0f, 1f) });
        SetGradient(column, gradient);
        SetGrowth(column, 0.5f, 3f);
        column.Play();

        StartCoroutine(FireLight(fire.transform, scale));
        Destroy(fire, fireSeconds + 14f);
    }

    private IEnumerator FlashLight(Transform parent, float intensity, float range, float duration) // éclair de l'explosion, qui retombe en vacillant
    {
        Light flash = parent.gameObject.AddComponent<Light>();

        flash.type = LightType.Point;
        flash.color = new Color(1f, 0.78f, 0.5f);
        flash.range = range;
        flash.shadows = LightShadows.None;

        float elapsed = 0f;

        while (elapsed < duration && flash != null)
        {
            elapsed += Time.deltaTime;

            float fade = 1f - elapsed / duration;
            float flicker = 0.75f + 0.25f * Mathf.PerlinNoise(elapsed * 35f, 0f);

            flash.intensity = intensity * fade * fade * flicker;
            yield return null;
        }

        if (flash != null)
        {
            flash.enabled = false;
        }
    }

    private IEnumerator FireLight(Transform parent, float scale) // lueur orange de l'incendie, qui vacille
    {
        Light glow = parent.gameObject.AddComponent<Light>();

        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.5f, 0.15f);
        glow.range = 10f * scale;
        glow.shadows = LightShadows.None;

        float elapsed = 0f;

        while (elapsed < fireSeconds && glow != null)
        {
            elapsed += Time.deltaTime;

            float fade = Mathf.Clamp01((fireSeconds - elapsed) / 5f);
            float flicker = 0.6f + 0.4f * Mathf.PerlinNoise(elapsed * 6f, scale);

            glow.intensity = 2.5f * scale * flicker * fade;
            yield return null;
        }
    }

    private IEnumerator DefeatVeil(Transform head) // Game Over : éclair aveuglant, on voit la boule de feu arriver, puis tout devient blanc
    {
        if (head == null || veilMaterial == null)
        {
            yield break;
        }

        Renderer veilRenderer = CreateVeil(head);
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        float elapsed = 0f;

        while (elapsed < defeatWatchSeconds)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / defeatWatchSeconds;
            float alpha = GetDefeatVeilAlpha(t);

            SetVeilAlpha(veilRenderer, block, alpha);
            yield return null;
        }

        // Blanc complet, le temps que le voile de décontamination soit lui aussi complètement blanc
        SetVeilAlpha(veilRenderer, block, 1f);
        yield return new WaitForSeconds(whiteHoldSeconds);

        elapsed = 0f;

        while (elapsed < 0.4f)
        {
            elapsed += Time.deltaTime;
            SetVeilAlpha(veilRenderer, block, 1f - elapsed / 0.4f);
            yield return null;
        }

        Destroy(veilRenderer.gameObject);
    }

    private static float GetDefeatVeilAlpha(float t) // éclair (blanc), creux (on voit le feu), puis blanc complet
    {
        if (t < 0.12f)
        {
            return 1f;
        }

        if (t < 0.4f)
        {
            return Mathf.Lerp(1f, 0.4f, (t - 0.12f) / 0.28f);
        }

        return Mathf.Lerp(0.4f, 1f, Mathf.SmoothStep(0f, 1f, (t - 0.4f) / 0.6f));
    }

    private Renderer CreateVeil(Transform head) // grand carré blanc collé devant les yeux du joueur
    {
        GameObject veil = GameObject.CreatePrimitive(PrimitiveType.Quad);

        Destroy(veil.GetComponent<Collider>());
        veil.name = "Eclair_Vue";
        veil.transform.SetParent(head, false);
        veil.transform.localPosition = new Vector3(0f, 0f, 0.15f);
        veil.transform.localScale = new Vector3(2f, 2f, 1f);

        Renderer veilRenderer = veil.GetComponent<Renderer>();

        veilRenderer.sharedMaterial = veilMaterial;
        return veilRenderer;
    }

    private static void SetVeilAlpha(Renderer veilRenderer, MaterialPropertyBlock block, float alpha) // règle la transparence du carré blanc
    {
        block.SetColor(BaseColorId, new Color(1f, 0.97f, 0.9f, alpha));
        veilRenderer.SetPropertyBlock(block);
    }

    // ------------------------------------------------------------------ OUTILS

    private void PrepareMaterials() // matériaux de fumée, de feu et d'éclair, à partir d'un matériau de particules de la scène
    {
        Material source = particleMaterial;

        if (source == null)
        {
            source = FindSceneParticleMaterial();
        }

        if (source == null)
        {
            Debug.LogWarning("FinalExplosion : aucun matériau de particules trouvé, seuls le son, la lumière et les vibrations seront joués.");
            return;
        }

        // Fumée et boule de feu : mélange normal (la fumée peut être sombre)
        smokeMaterial = new Material(source);
        smokeMaterial.SetColor(BaseColorId, Color.white);

        // Feu et étincelles : mélange additif (la lumière s'ajoute, comme un vrai feu)
        fireMaterial = new Material(source);
        fireMaterial.SetColor(BaseColorId, Color.white);
        fireMaterial.SetFloat("_Blend", 2f);
        fireMaterial.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        fireMaterial.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
        fireMaterial.SetFloat("_ZWrite", 0f);

        // Éclair devant les yeux : dessiné par-dessus tout
        veilMaterial = new Material(source);
        veilMaterial.SetTexture("_BaseMap", null);
        veilMaterial.renderQueue = 4000;
    }

    private Material FindSceneParticleMaterial() // reprend le matériau du gaz (ou d'autres particules) déjà présent dans la scène
    {
        ParticleSystemRenderer[] renderers = FindObjectsByType<ParticleSystemRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Material fallback = null;

        foreach (ParticleSystemRenderer particleRenderer in renderers)
        {
            Material material = particleRenderer.sharedMaterial;

            if (material == null)
            {
                continue;
            }

            if (material.name.Contains("Gaz"))
            {
                return material;
            }

            if (fallback == null)
            {
                fallback = material;
            }
        }

        return fallback;
    }

    private ParticleSystem CreateEmitter(string emitterName, Transform parent, Material material, float duration) // émetteur vide, prêt à régler
    {
        GameObject go = new GameObject(emitterName);

        go.transform.SetParent(parent, false);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;

        main.duration = duration;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;

        var emission = ps.emission;

        emission.rateOverTime = 0f;

        go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
        return ps;
    }

    private static void SetBurst(ParticleSystem ps, int count) // toutes les particules partent d'un coup
    {
        var emission = ps.emission;

        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
    }

    private static void SetGradient(ParticleSystem ps, Gradient gradient) // couleur et transparence pendant la vie de la particule
    {
        var color = ps.colorOverLifetime;

        color.enabled = true;
        color.color = new ParticleSystem.MinMaxGradient(gradient);
    }

    private static void SetFade(ParticleSystem ps, Color start, Color end, float startAlpha) // passe d'une couleur à l'autre en s'effaçant
    {
        Gradient gradient = new Gradient();

        gradient.SetKeys(
            new[] { new GradientColorKey(start, 0f), new GradientColorKey(end, 1f) },
            new[] { new GradientAlphaKey(startAlpha, 0f), new GradientAlphaKey(0f, 1f) });
        SetGradient(ps, gradient);
    }

    private static void SetGrowth(ParticleSystem ps, float startSize, float endSize) // la particule grossit (ou rétrécit) pendant sa vie
    {
        var size = ps.sizeOverLifetime;

        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, startSize, 1f, endSize));
    }

    private void PlaySound(AudioClip clip, Vector3 position, float volume, float pitch, float spatial, float maxDistance) // son ponctuel placé dans le monde
    {
        if (clip == null)
        {
            return;
        }

        GameObject go = new GameObject("Son_" + clip.name);

        go.transform.position = position;

        AudioSource source = go.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.spatialBlend = spatial;
        source.minDistance = 3f;
        source.maxDistance = maxDistance;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.Play();
        Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.5f);
    }

    private static AudioClip CreateRumble(float seconds) // grondement grave qui monte, fabriqué par le code
    {
        const int frequency = 44100;

        int count = (int)(frequency * seconds);
        float[] data = new float[count];
        System.Random random = new System.Random(19);
        float low = 0f;
        float lower = 0f;
        float phase = 0f;

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / frequency;
            float noise = (float)(random.NextDouble() * 2.0 - 1.0);

            low += (noise - low) * 0.015f;       // grondement
            lower += (low - lower) * 0.05f;      // encore plus grave
            phase += 2f * Mathf.PI * Mathf.Lerp(32f, 45f, t / seconds) / frequency;

            float swell = Mathf.Clamp01(t / seconds);
            float hum = Mathf.Sin(phase) * 0.35f;

            data[i] = Mathf.Clamp(swell * swell * (lower * 9f + low * 3f + hum), -1f, 1f);
        }

        AudioClip clip = AudioClip.Create("Grondement_Synth", count, 1, frequency, false);

        clip.SetData(data, 0);
        return clip;
    }

    private static Transform GetHead() // la tête du joueur (caméra du casque)
    {
        Camera main = Camera.main;

        return main != null ? main.transform : null;
    }

    private static Vector3 GetPointInFront(Transform head, float distance) // point devant le joueur, à hauteur de poitrine, sans traverser un mur
    {
        if (head == null)
        {
            return Vector3.zero;
        }

        Vector3 forward = head.forward;

        forward.y = 0f;

        if (forward.sqrMagnitude < 0.01f)
        {
            forward = Vector3.forward;
        }

        forward.Normalize();

        Vector3 origin = head.position + Vector3.down * 0.4f;
        float reach = distance;

        // Si un mur est plus proche, l'explosion a lieu juste devant ce mur
        if (Physics.Raycast(origin, forward, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            reach = Mathf.Max(1.5f, hit.distance - 0.5f);
        }

        return origin + forward * reach;
    }
}
