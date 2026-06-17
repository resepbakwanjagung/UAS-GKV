using UnityEngine;

/// <summary>
/// AudioManager — Singleton yang mengelola seluruh sound effect game Neon Bound.
/// Semua suara di-generate secara prosedural menggunakan AudioClip sintetis,
/// sehingga tidak memerlukan file audio eksternal.
/// Cara pakai: AudioManager.Play(SFX.Jump); dari script manapun.
/// </summary>
public class AudioManager : MonoBehaviour
{
    // ─── Singleton ──────────────────────────────────────────────────────────
    public static AudioManager Instance { get; private set; }

    // ─── Enum daftar SFX ────────────────────────────────────────────────────
    public enum SFX
    {
        Jump,       // suara lompat — nada pendek naik
        Score,      // suara dapat poin — nada "ding" ceria
        Death,      // suara mati — nada turun dramatis
        GameOver,   // suara game over — akord minor
        Restart     // suara restart — nada singkat cerah
    }

    // ─── AudioSource pool ───────────────────────────────────────────────────
    private AudioSource[] sources;
    private int sourceIndex = 0;
    private const int POOL_SIZE = 8; // Bisa main beberapa suara bersamaan

    // ─── Volume master ──────────────────────────────────────────────────────
    [Range(0f, 1f)]
    public float masterVolume = 0.75f;

    // ═══════════════════════════════════════════════════════════════════════
    // LIFECYCLE
    // ═══════════════════════════════════════════════════════════════════════

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Buat pool AudioSource
        sources = new AudioSource[POOL_SIZE];
        for (int i = 0; i < POOL_SIZE; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
        }
    }

    // ─── Public API ─────────────────────────────────────────────────────────

    public static void Play(SFX sfx)
    {
        EnsureInstance();
        Instance.PlaySFX(sfx);
    }

    public static void EnsureInstance()
    {
        if (Instance != null) return;
        GameObject obj = new GameObject("AudioManager");
        obj.AddComponent<AudioManager>();
    }

    // ═══════════════════════════════════════════════════════════════════════
    // PLAY LOGIC
    // ═══════════════════════════════════════════════════════════════════════

    private void PlaySFX(SFX sfx)
    {
        AudioClip clip = GenerateClip(sfx);
        if (clip == null) return;

        AudioSource src = GetNextSource();
        src.volume = masterVolume;
        src.pitch = 1f;
        src.clip = clip;
        src.Play();
    }

    private AudioSource GetNextSource()
    {
        // Ambil source yang tidak sedang dipakai, atau gunakan round-robin
        for (int i = 0; i < POOL_SIZE; i++)
        {
            int idx = (sourceIndex + i) % POOL_SIZE;
            if (!sources[idx].isPlaying)
            {
                sourceIndex = (idx + 1) % POOL_SIZE;
                return sources[idx];
            }
        }
        // Fallback: ambil source berikutnya paksa
        AudioSource fallback = sources[sourceIndex];
        sourceIndex = (sourceIndex + 1) % POOL_SIZE;
        return fallback;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // PROCEDURAL CLIP GENERATOR
    // Semua suara dibuat murni dari matematika (sinusoidal, noise, ADSR)
    // ═══════════════════════════════════════════════════════════════════════

    private AudioClip GenerateClip(SFX sfx)
    {
        switch (sfx)
        {
            case SFX.Jump:      return GenerateJump();
            case SFX.Score:     return GenerateScore();
            case SFX.Death:     return GenerateDeath();
            case SFX.GameOver:  return GenerateGameOver();
            case SFX.Restart:   return GenerateRestart();
            default:            return null;
        }
    }

    // ────────────────────────────────────────────────────────────────────────
    // JUMP — nada pendek naik, seperti "woosh" elektronik
    // Frekuensi mulai dari 320 Hz naik ke 620 Hz dalam 0.12 detik
    // ────────────────────────────────────────────────────────────────────────
    private AudioClip GenerateJump()
    {
        int sampleRate = 44100;
        float duration = 0.12f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / samples;

            // Frekuensi naik secara eksponensial
            float freq = Mathf.Lerp(320f, 620f, progress * progress);
            float wave = Mathf.Sin(2f * Mathf.PI * freq * t);

            // ADSR: attack cepat, decay + release
            float envelope = Mathf.Pow(1f - progress, 0.5f);

            data[i] = wave * envelope * 0.55f;
        }

        return CreateClip("Jump", data, sampleRate);
    }

    // ────────────────────────────────────────────────────────────────────────
    // SCORE — "ding" ceria, dua nada pendek
    // Nada pertama 660 Hz lalu 880 Hz (interval major third)
    // ────────────────────────────────────────────────────────────────────────
    private AudioClip GenerateScore()
    {
        int sampleRate = 44100;
        float duration = 0.20f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];

        int half = samples / 2;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / samples;

            float freq = (i < half) ? 660f : 880f;
            float localProgress = (i < half)
                ? (float)i / half
                : (float)(i - half) / half;

            float wave = Mathf.Sin(2f * Mathf.PI * freq * t);

            // Envelope: attack pendek, decay lambat
            float envelope = Mathf.Pow(1f - localProgress, 1.5f);

            data[i] = wave * envelope * 0.5f;
        }

        return CreateClip("Score", data, sampleRate);
    }

    // ────────────────────────────────────────────────────────────────────────
    // DEATH — suara "thud" + nada turun cepat
    // Kombinasi low-frequency thud (80 Hz) + sweep turun (400→80 Hz)
    // ────────────────────────────────────────────────────────────────────────
    private AudioClip GenerateDeath()
    {
        int sampleRate = 44100;
        float duration = 0.35f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            float progress = (float)i / samples;

            // Komponen 1: nada turun cepat
            float sweepFreq = Mathf.Lerp(440f, 80f, progress);
            float sweepWave = Mathf.Sin(2f * Mathf.PI * sweepFreq * t);

            // Komponen 2: thud low (perkusi)
            float thudFreq = 90f;
            float thudDecay = Mathf.Exp(-progress * 12f);
            float thudWave = Mathf.Sin(2f * Mathf.PI * thudFreq * t) * thudDecay;

            // Sedikit noise untuk efek "crash"
            float noise = (Random.value * 2f - 1f) * 0.15f * Mathf.Exp(-progress * 8f);

            float envelope = Mathf.Pow(1f - progress, 0.7f);

            data[i] = (sweepWave * 0.5f + thudWave * 0.35f + noise) * envelope * 0.65f;
        }

        return CreateClip("Death", data, sampleRate);
    }

    // ────────────────────────────────────────────────────────────────────────
    // GAME OVER — akord minor singkat, dramatis
    // Tiga nada: 220, 262, 311 Hz (A minor chord) secara berurutan
    // ────────────────────────────────────────────────────────────────────────
    private AudioClip GenerateGameOver()
    {
        int sampleRate = 44100;
        float duration = 0.70f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];

        float[] noteFreqs = { 220f, 262f, 311f };
        int noteSamples = samples / noteFreqs.Length;

        for (int n = 0; n < noteFreqs.Length; n++)
        {
            float freq = noteFreqs[n];
            int start = n * noteSamples;
            int end = Mathf.Min(start + noteSamples, samples);

            for (int i = start; i < end; i++)
            {
                float t = (float)i / sampleRate;
                float progress = (float)(i - start) / noteSamples;

                float wave = Mathf.Sin(2f * Mathf.PI * freq * t);
                // Tambah harmonik kedua untuk suara lebih kaya
                wave += 0.3f * Mathf.Sin(2f * Mathf.PI * freq * 2f * t);

                float envelope = Mathf.Exp(-progress * 4f);

                data[i] += wave * envelope * 0.4f;
            }
        }

        return CreateClip("GameOver", data, sampleRate);
    }

    // ────────────────────────────────────────────────────────────────────────
    // RESTART — nada singkat cerah naik, seperti "power up"
    // Tiga nada pendek naik: 440, 550, 660 Hz (major chord arpeggio)
    // ────────────────────────────────────────────────────────────────────────
    private AudioClip GenerateRestart()
    {
        int sampleRate = 44100;
        float duration = 0.25f;
        int samples = Mathf.RoundToInt(sampleRate * duration);
        float[] data = new float[samples];

        float[] noteFreqs = { 440f, 550f, 660f };
        int noteSamples = samples / noteFreqs.Length;

        for (int n = 0; n < noteFreqs.Length; n++)
        {
            float freq = noteFreqs[n];
            int start = n * noteSamples;
            int end = Mathf.Min(start + noteSamples, samples);

            for (int i = start; i < end; i++)
            {
                float t = (float)i / sampleRate;
                float progress = (float)(i - start) / noteSamples;

                float wave = Mathf.Sin(2f * Mathf.PI * freq * t);
                float envelope = Mathf.Pow(1f - progress, 1.2f);

                data[i] = wave * envelope * 0.5f;
            }
        }

        return CreateClip("Restart", data, sampleRate);
    }

    // ─── Helper: buat AudioClip dari array float ─────────────────────────────
    private AudioClip CreateClip(string clipName, float[] data, int sampleRate)
    {
        AudioClip clip = AudioClip.Create(clipName, data.Length, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
