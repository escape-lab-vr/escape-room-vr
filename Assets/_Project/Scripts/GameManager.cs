// GameManager.cs
// Rôle : gestion de projet et intégration (Allan)
// Chef d'orchestre de la partie : il relie les énigmes (Jolin), les portes et l'ambiance (Brunel)
// et le minuteur (Sarata).
//   - Temps par salle (« Use Room Timers » coché) : chaque salle a son propre temps fixe, affiché dès le hall.
//                    Hall : dès le début de la partie. Labo 1 : à l'entrée du labo (OnConfinement de Brunel).
//                    Labo 2 : quand la porte PorteLab2 s'ouvre. Temps d'une salle écoulé -> Game Over.
//   - Ancien mode  : « Use Room Timers » décoché -> un seul minuteur, qui part à l'entrée du labo
//                    (ou dès le début si « Start Timer On Lab Entry » est décoché).
//   - Références   : si Timer, Ambiance, Alarm ou Exit Door sont vides (ex. : greybox reconstruite),
//                    le GameManager les retrouve tout seul dans la scène.
//   - Progression  : une énigme réussie appelle PuzzleSolved(numéro) -> la porte associée s'ouvre.
//   - Fin proche   : pendant la dernière minute, l'alarme passe en mode « fin proche ».
//   - Victoire     : le joueur atteint le point de rassemblement dehors (OnEvacuationReussie de Brunel)
//                    -> minuteur arrêté, temps affiché. Option : gagner dès que la porte de sortie s'ouvre.
//   - Échec        : le temps est écoulé -> décontamination.
//   - Recommencer  : RestartGame() recharge la scène.
//   - Explosions   : « Final Explosions » coché -> explosion avant la décontamination (Game Over)
//                    et pavillon qui explose derrière le joueur (victoire). Voir FinalExplosion.cs.
// Brancher une énigme (sans code) : sur son événement de réussite, cliquer +, glisser le GameManager,
// choisir GameManager -> PuzzleSolved (int) et entrer le numéro de l'énigme (0 = la première).
// Tester sans énigme : en mode Play, clic droit sur le composant -> « Test : réussir l'énigme suivante ».
// Emplacement : Assets/_Project/Scripts/GameManager.cs

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Won, Lost }

    public enum RoomPhase { None, Hall, Lab1, Lab2 }

    [System.Serializable]
    public class PuzzleStep
    {
        [Tooltip("Nom de l'énigme, pour s'y retrouver dans l'Inspector.")]
        public string name;

        [Tooltip("Porte ouverte quand l'énigme est réussie (peut rester vide).")]
        public ZoneDoor doorToOpen;

        [Tooltip("Actions en plus quand l'énigme est réussie (ex. : Fuite_Gaz -> FuiteGaz.Arreter).")]
        public UnityEvent onSolved;

        [HideInInspector]
        public bool isSolved;
    }

    [Header("Énigmes, dans l'ordre du jeu")]
    [SerializeField] private PuzzleStep[] puzzles;

    [Header("Minuteur (Sarata)")]
    [SerializeField] private MinuteurJeu timer;
    [Tooltip("Coché : le minuteur part à l'entrée du labo (OnConfinement). Décoché : dès le début de la partie.")]
    [SerializeField] private bool startTimerOnLabEntry = true;
    [Tooltip("Secondes restantes à partir desquelles l'alarme passe en « fin proche » (dans la dernière salle).")]
    [SerializeField] private float finalMinuteThreshold = 60f;

    [Header("Temps par salle")]
    [Tooltip("Coché : chaque salle a son propre temps fixe (hall, labo 1, labo 2). Décoché : un seul minuteur.")]
    [SerializeField] private bool useRoomTimers = true;
    [SerializeField] private float hallSeconds = 180f;
    [SerializeField] private float lab1Seconds = 210f;
    [SerializeField] private float lab2Seconds = 210f;
    [Tooltip("Porte dont l'ouverture lance le temps du labo 2.")]
    [SerializeField] private string lab2DoorName = "PorteLab2";

    [Header("Décor et ambiance (Brunel)")]
    [SerializeField] private SequenceAmbiance ambiance;
    [SerializeField] private AlarmeController alarm;
    [Tooltip("Porte de sortie (PorteSortie). Utilisée pour la victoire seulement si la case ci-dessous est décochée.")]
    [SerializeField] private ZoneDoor exitDoor;
    [Tooltip("Coché : victoire au point de rassemblement dehors (OnEvacuationReussie). Décoché : dès que la porte de sortie s'ouvre.")]
    [SerializeField] private bool winOnEvacuation = true;

    [Header("Écrans de fin (optionnels)")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text victoryTimeText;
    [SerializeField] private GameObject defeatPanel;

    [Header("Explosions de fin")]
    [Tooltip("Coché : explosion au Game Over (avant la décontamination) et le pavillon explose derrière le joueur à la victoire.")]
    [SerializeField] private bool finalExplosions = true;

    [Header("Événements")]
    public UnityEvent onGameWon;
    public UnityEvent onGameLost;

    public GameState State { get; private set; } = GameState.Playing;
    public RoomPhase CurrentRoom { get; private set; } = RoomPhase.None;
    public float TotalElapsedSeconds => totalElapsedSeconds;

    private const string ExitDoorName = "PorteSortie";

    private bool finalMinuteTriggered;
    private float totalElapsedSeconds;
    private ZoneDoor lab2Door;
    private FinalExplosion finalExplosion;

    private void Awake() // retrouve les références manquantes et prépare le minuteur avant son Start()
    {
        FindMissingReferences();

        // Le minuteur ne doit pas partir tout seul : c'est le GameManager qui le lance
        if ((useRoomTimers || startTimerOnLabEntry) && timer != null)
        {
            timer.DesactiverDemarrageAuto();
        }

        PrepareFinalExplosion();
    }

    private void PrepareFinalExplosion() // ajoute les explosions de fin si la case est cochée
    {
        if (!finalExplosions)
        {
            return;
        }

        finalExplosion = GetComponent<FinalExplosion>();

        if (finalExplosion == null)
        {
            finalExplosion = gameObject.AddComponent<FinalExplosion>();
        }
    }

    private void Start() // prépare la partie et branche les événements des autres scripts
    {
        HidePanel(victoryPanel);
        HidePanel(defeatPanel);

        if (timer != null)
        {
            timer.DefaiteGereeParGameManager = true;
            timer.OnTempsEcoule.AddListener(LoseGame);
        }

        if (winOnEvacuation && ambiance != null)
        {
            ambiance.OnEvacuationReussie.AddListener(WinGame);
        }
        else if (exitDoor != null)
        {
            exitDoor.OnOpened.AddListener(WinGame);
        }

        if (useRoomTimers)
        {
            StartRoomTimers();
            return;
        }

        if (startTimerOnLabEntry && ambiance != null)
        {
            ambiance.OnConfinement.AddListener(StartTimer);
        }
        else
        {
            StartTimer();
        }
    }

    private void StartRoomTimers() // branche les trois salles et lance le temps du hall
    {
        if (ambiance != null)
        {
            ambiance.OnConfinement.AddListener(EnterLab1);
        }

        lab2Door = FindDoorByName(lab2DoorName);

        if (lab2Door != null)
        {
            lab2Door.OnOpened.AddListener(EnterLab2);
        }

        StartRoom(RoomPhase.Hall);
    }

    public void EnterLab1() // le joueur entre dans le labo 1 : nouveau temps
    {
        StartRoom(RoomPhase.Lab1);
    }

    public void EnterLab2() // la porte du labo 2 s'ouvre : nouveau temps
    {
        StartRoom(RoomPhase.Lab2);
    }

    private void StartRoom(RoomPhase room) // lance le temps fixe d'une salle (jamais de retour en arrière)
    {
        if (timer == null || State != GameState.Playing)
        {
            return;
        }

        if (room <= CurrentRoom)
        {
            return;
        }

        CurrentRoom = room;
        finalMinuteTriggered = false;

        float seconds = GetRoomSeconds(room);
        string roomName = GetRoomName(room);

        timer.DemarrerSalle(seconds, roomName);
        Debug.Log($"GameManager : {roomName}, {seconds} s.");
    }

    private float GetRoomSeconds(RoomPhase room) // temps fixe de chaque salle
    {
        if (room == RoomPhase.Lab1)
        {
            return lab1Seconds;
        }

        if (room == RoomPhase.Lab2)
        {
            return lab2Seconds;
        }

        return hallSeconds;
    }

    private string GetRoomName(RoomPhase room) // nom affiché dans l'annonce du minuteur
    {
        if (room == RoomPhase.Lab1)
        {
            return "Labo 1";
        }

        if (room == RoomPhase.Lab2)
        {
            return "Labo 2";
        }

        return "Hall d'entrée";
    }

    private void Update() // surveille la dernière minute pour déclencher l'alarme
    {
        if (State != GameState.Playing)
        {
            return;
        }

        if (timer == null || !timer.EstEnCours)
        {
            return;
        }

        // Temps total de la partie, pour l'afficher à la victoire (le menu pause met deltaTime à 0)
        totalElapsedSeconds += Time.deltaTime;

        if (finalMinuteTriggered)
        {
            return;
        }

        // Avec le temps par salle, l'alarme « fin proche » ne sonne que dans la dernière salle
        if (useRoomTimers && CurrentRoom != RoomPhase.Lab2)
        {
            return;
        }

        if (timer.TempsRestant <= finalMinuteThreshold)
        {
            finalMinuteTriggered = true;

            if (alarm != null)
            {
                alarm.FinProche();
            }
        }
    }

    public void PuzzleSolved(int puzzleIndex) // appelée par une énigme quand elle est réussie
    {
        if (State != GameState.Playing)
        {
            return;
        }

        if (puzzles == null || puzzleIndex < 0 || puzzleIndex >= puzzles.Length)
        {
            Debug.LogWarning($"GameManager : énigme {puzzleIndex} inconnue.");
            return;
        }

        PuzzleStep step = puzzles[puzzleIndex];

        if (step.isSolved)
        {
            return;
        }

        step.isSolved = true;
        Debug.Log($"GameManager : énigme {puzzleIndex} réussie ({step.name}).");

        if (step.doorToOpen != null)
        {
            step.doorToOpen.Open();
        }

        step.onSolved?.Invoke();

        // Sans fin prévue (ni évacuation, ni porte de sortie), la victoire arrive quand toutes les énigmes sont réussies
        if (!HasEndTrigger() && AllPuzzlesSolved())
        {
            WinGame();
        }
    }

    public void RestartGame() // recharge la scène pour une nouvelle partie
    {
        Scene currentScene = SceneManager.GetActiveScene();

        Time.timeScale = 1f;
        SceneManager.LoadScene(currentScene.path);
    }

    private void StartTimer() // lance le compte à rebours de Sarata
    {
        if (timer == null || State != GameState.Playing)
        {
            return;
        }

        if (!timer.EstEnCours)
        {
            timer.Demarrer();
        }
    }

    private void WinGame() // la sortie est ouverte : victoire
    {
        if (State != GameState.Playing)
        {
            return;
        }

        State = GameState.Won;

        if (timer != null)
        {
            timer.Arreter();
        }

        // L'évacuation de Brunel coupe déjà l'alarme ; sinon, on le fait ici
        if (!winOnEvacuation && alarm != null)
        {
            alarm.Victoire();
        }

        ShowVictoryTime();
        ShowPanel(victoryPanel);

        if (finalExplosion != null)
        {
            finalExplosion.PlayVictory();
        }

        onGameWon?.Invoke();
        Debug.Log("GameManager : victoire !");
    }

    private void LoseGame() // le temps est écoulé : échec
    {
        if (State != GameState.Playing)
        {
            return;
        }

        State = GameState.Lost;

        if (finalExplosion != null)
        {
            finalExplosion.PlayDefeat(StartDecontamination);
            return;
        }

        StartDecontamination();
    }

    private void StartDecontamination() // voile de décontamination, puis écran de défaite
    {
        if (ambiance != null)
        {
            ambiance.Decontamination(AfficherDefaite);
            return;
        }

        AfficherDefaite();
    }

    private void AfficherDefaite()
    {
        timer?.AfficherDefaite();
        ShowPanel(defeatPanel);
        onGameLost?.Invoke();
        Debug.Log("GameManager : temps écoulé, partie perdue.");
    }

    private void FindMissingReferences() // cherche dans la scène les objets non renseignés dans l'Inspector
    {
        if (timer == null)
        {
            timer = FindFirstObjectByType<MinuteurJeu>();
        }

        if (ambiance == null)
        {
            ambiance = FindFirstObjectByType<SequenceAmbiance>();
        }

        if (alarm == null)
        {
            alarm = FindFirstObjectByType<AlarmeController>();
        }

        if (exitDoor == null)
        {
            exitDoor = FindDoorByName(ExitDoorName);
        }
    }

    private ZoneDoor FindDoorByName(string doorName) // trouve une porte précise parmi toutes les ZoneDoor de la scène
    {
        ZoneDoor[] doors = FindObjectsByType<ZoneDoor>(FindObjectsSortMode.None);

        foreach (ZoneDoor door in doors)
        {
            if (door.name == doorName)
            {
                return door;
            }
        }

        Debug.LogWarning($"GameManager : porte « {doorName} » introuvable dans la scène.");
        return null;
    }

    private bool HasEndTrigger() // vrai si la victoire est déclenchée par l'évacuation ou la porte de sortie
    {
        if (winOnEvacuation && ambiance != null)
        {
            return true;
        }

        return exitDoor != null;
    }

    private bool AllPuzzlesSolved() // vrai si toutes les énigmes sont réussies
    {
        foreach (PuzzleStep step in puzzles)
        {
            if (!step.isSolved)
            {
                return false;
            }
        }

        return true;
    }

    private void ShowVictoryTime() // affiche le temps mis pour s'échapper
    {
        if (victoryTimeText == null || timer == null)
        {
            return;
        }

        float elapsedSeconds = useRoomTimers ? totalElapsedSeconds : timer.DureeEnSecondes - timer.TempsRestant;
        int totalSeconds = Mathf.CeilToInt(elapsedSeconds);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        victoryTimeText.text = $"Temps : {minutes:00}:{seconds:00}";
    }

    private void ShowPanel(GameObject panel) // affiche un écran de fin s'il existe
    {
        if (panel != null)
        {
            panel.SetActive(true);
        }
    }

    private void HidePanel(GameObject panel) // cache un écran de fin s'il existe
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    [ContextMenu("Test : réussir l'énigme suivante")]
    private void SolveNextPuzzleForTest() // simule la réussite de la prochaine énigme
    {
        if (puzzles == null)
        {
            return;
        }

        for (int i = 0; i < puzzles.Length; i++)
        {
            if (!puzzles[i].isSolved)
            {
                PuzzleSolved(i);
                return;
            }
        }
    }

    [ContextMenu("Test : entrée du labo")]
    private void EnterLabForTest() // simule l'entrée du joueur dans le labo (fuite + départ du minuteur)
    {
        if (ambiance != null)
        {
            ambiance.EntreeLabo();
        }
    }

    [ContextMenu("Test : ouverture du labo 2")]
    private void EnterLab2ForTest() // simule l'ouverture de la porte du labo 2 (temps du labo 2)
    {
        EnterLab2();
    }

    [ContextMenu("Test : temps écoulé")]
    private void LoseGameForTest() // simule la fin du temps
    {
        LoseGame();
    }
}
