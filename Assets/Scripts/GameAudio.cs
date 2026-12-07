using UnityEngine;

public enum Sfx
{
    Jump,
    Land,
    Swing,
    Hit,
    Ko,
    UiClick,
    Tick,
    Confirm,
    GameOver,
    Footstep,
    Swing2
}

public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance { get; private set; }

    [SerializeField] private int voiceCount = 6;
    [SerializeField] private float minPitch = 0.95f;
    [SerializeField] private float maxPitch = 1.05f;
    [SerializeField] private float minVolume = 0.9f;
    [SerializeField] private float maxVolume = 1f;

    private readonly AudioClip[][] banks = new AudioClip[11][];
    private AudioSource[] sources;
    private int nextVoice;

    private static readonly string[] FolderNames =
    {
        "Jump",
        "Land",
        "Swing",
        "Hit",
        "Ko",
        "Ui",
        "Tick",
        "Confirm",
        "GameOver",
        "Footstep",
        "Swing2"
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
            return;

        var go = new GameObject("Game Audio");
        go.AddComponent<GameAudio>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sources = new AudioSource[Mathf.Max(1, voiceCount)];
        for (int i = 0; i < sources.Length; i++)
        {
            var sourceGo = new GameObject("SFX Voice " + (i + 1));
            sourceGo.transform.SetParent(transform, false);

            var source = sourceGo.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            sources[i] = source;
        }

        for (int i = 0; i < banks.Length; i++)
        {
            string path = "Audio/SFX/" + FolderNames[i];
            banks[i] = Resources.LoadAll<AudioClip>(path);
        }
    }

    public void Play(Sfx sfx, float volumeScale = 1f)
    {
        if (sources == null || banks == null)
            return;

        int index = (int)sfx;
        if (index < 0 || index >= banks.Length)
            return;

        AudioClip[] bank = banks[index];
        if (bank == null || bank.Length == 0)
            return;

        AudioSource source = sources[nextVoice];
        nextVoice = (nextVoice + 1) % sources.Length;

        source.pitch = Random.Range(minPitch, maxPitch);
        float volume = Mathf.Clamp01(volumeScale) * Random.Range(minVolume, maxVolume);
        source.PlayOneShot(bank[Random.Range(0, bank.Length)], volume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
