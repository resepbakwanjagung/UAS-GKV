using UnityEngine;
using TMPro;

public class NeonVisuals : MonoBehaviour
{
    public Color backgroundColorA = new Color(0.03f, 0.04f, 0.09f);
    public Color backgroundColorB = new Color(0.08f, 0.02f, 0.13f);
    public Color fallbackTrailColor = new Color(0f, 0.95f, 1f);
    public Color pipeColor = new Color(1f, 0.12f, 0.42f);
    public Color gridColor = new Color(0.18f, 0.95f, 1f, 0.22f);

    public float pulseSpeed = 1.8f;
    public float gridSpeed = 1.2f;
    public float gridSpacing = 1.4f;
    public float scoreFlashDuration = 0.16f;
    public float deathShakeDuration = 0.28f;
    public float deathShakeStrength = 0.16f;

    private Transform gridRoot;
    private float gridOffset;
    private float scoreFlashTimer;
    private float shakeTimer;
    private Vector3 cameraStartPosition;
    private TMP_Text floatingScoreText;
    private float floatingScoreTimer;
    private Vector3 floatingScoreStartPosition;

    private void Start()
    {
        CreateGrid();
        ApplyExistingVisuals();
    }

    private void Update()
    {
        PulseCameraBackground();
        MoveGrid();
        TintPipes();
        AnimateFloatingScore();
        ShakeCamera();
    }

    public static void EnsureInstance()
    {
        if (FindAnyObjectByType<NeonVisuals>() != null) return;

        GameObject visualObject = new GameObject("Neon Visuals");
        visualObject.AddComponent<NeonVisuals>();
    }

    public static void AddPlayerTrail(GameObject target)
    {
        NeonVisuals visuals = FindAnyObjectByType<NeonVisuals>();

        if (visuals == null)
        {
            EnsureInstance();
            visuals = FindAnyObjectByType<NeonVisuals>();
        }

        if (visuals != null)
        {
            visuals.AddTrail(target);
        }
    }

    public static void ScoreFlash()
    {
        NeonVisuals visuals = FindAnyObjectByType<NeonVisuals>();

        if (visuals != null)
        {
            visuals.scoreFlashTimer = visuals.scoreFlashDuration;
            visuals.ShowFloatingScore();
        }
    }

    public static void DeathShake()
    {
        NeonVisuals visuals = FindAnyObjectByType<NeonVisuals>();

        if (visuals != null)
        {
            visuals.StartDeathShake();
        }
    }

    private void ApplyExistingVisuals()
    {
        playerMovement player = FindAnyObjectByType<playerMovement>();

        if (player != null)
        {
            AddTrail(player.gameObject);
        }

        TintPipes();
    }

    private void AddTrail(GameObject target)
    {
        TrailRenderer oldTrail = target.GetComponent<TrailRenderer>();

        if (oldTrail != null)
        {
            Destroy(oldTrail);
        }

        Transform trailAnchor = target.transform.Find("Trail Anchor");

        if (trailAnchor == null)
        {
            GameObject anchorObject = new GameObject("Trail Anchor");
            trailAnchor = anchorObject.transform;
            trailAnchor.SetParent(target.transform, false);
        }

        trailAnchor.localPosition = new Vector3(-0.78f, 0f, 0f);
        TrailRenderer trail = trailAnchor.GetComponent<TrailRenderer>();

        if (trail == null)
        {
            trail = trailAnchor.gameObject.AddComponent<TrailRenderer>();
        }

        trail.time = 0.62f;
        trail.startWidth = 0.34f;
        trail.endWidth = 0f;
        trail.minVertexDistance = 0.05f;
        trail.emitting = true;
        trail.numCapVertices = 4;
        trail.numCornerVertices = 4;
        trail.sortingOrder = 20;
        trail.material = CreateLineMaterial();

        Color trailStartColor = fallbackTrailColor;
        SpriteRenderer playerRenderer = target.GetComponent<SpriteRenderer>();

        if (playerRenderer != null)
        {
            trailStartColor = playerRenderer.color;
        }

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(trailStartColor, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new[]
            {
                new GradientAlphaKey(0.85f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );

        trail.colorGradient = gradient;
    }

    private void TintPipes()
    {
        GameObject[] pipes = GameObject.FindGameObjectsWithTag("pipa");
        float glow = 0.8f + Mathf.PingPong(Time.time * pulseSpeed, 0.2f);
        Color color = pipeColor * glow;
        color.a = 1f;

        foreach (GameObject pipe in pipes)
        {
            SpriteRenderer pipeRenderer = pipe.GetComponent<SpriteRenderer>();

            if (pipeRenderer != null)
            {
                pipeRenderer.color = color;
            }
        }
    }

    private void ShowFloatingScore()
    {
        if (floatingScoreText == null)
        {
            CreateFloatingScoreText();
        }

        playerMovement player = FindAnyObjectByType<playerMovement>();

        if (player != null)
        {
            floatingScoreStartPosition = player.transform.position + new Vector3(0.15f, 1.05f, 0f);
        }
        else
        {
            floatingScoreStartPosition = new Vector3(-2f, 1.5f, 0f);
        }

        floatingScoreText.text = "+1";
        floatingScoreText.color = Color.white;
        floatingScoreText.fontSize = 5f;
        floatingScoreText.transform.position = floatingScoreStartPosition;
        floatingScoreText.gameObject.SetActive(true);
        floatingScoreTimer = 0.55f;
    }

    private void CreateFloatingScoreText()
    {
        GameObject textObject = new GameObject("Floating Score Text");
        floatingScoreText = textObject.AddComponent<TextMeshPro>();
        floatingScoreText.alignment = TextAlignmentOptions.Center;
        Renderer textRenderer = textObject.GetComponent<Renderer>();
        if (textRenderer != null)
        {
            textRenderer.sortingOrder = 40;
        }

        textObject.SetActive(false);
    }

    private void AnimateFloatingScore()
    {
        if (floatingScoreText == null || floatingScoreTimer <= 0f) return;

        floatingScoreTimer -= Time.deltaTime;
        float progress = 1f - floatingScoreTimer / 0.55f;
        floatingScoreText.transform.position = floatingScoreStartPosition + new Vector3(0f, progress * 0.75f, 0f);
        floatingScoreText.color = new Color(1f, 1f, 1f, Mathf.Clamp01(floatingScoreTimer / 0.55f));

        if (floatingScoreTimer <= 0f)
        {
            floatingScoreText.gameObject.SetActive(false);
        }
    }

    private void PulseCameraBackground()
    {
        if (Camera.main == null) return;

        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        Color targetColor = Color.Lerp(backgroundColorA, backgroundColorB, pulse);

        if (scoreFlashTimer > 0f)
        {
            float flash = scoreFlashTimer / scoreFlashDuration;
            targetColor = Color.Lerp(targetColor, Color.white, flash * 0.25f);
            scoreFlashTimer -= Time.deltaTime;
        }

        Camera.main.backgroundColor = targetColor;
    }

    private void StartDeathShake()
    {
        if (Camera.main == null) return;

        cameraStartPosition = Camera.main.transform.position;
        shakeTimer = deathShakeDuration;
    }

    private void ShakeCamera()
    {
        if (Camera.main == null || shakeTimer <= 0f) return;

        shakeTimer -= Time.deltaTime;
        Vector2 shake = Random.insideUnitCircle * deathShakeStrength;
        Camera.main.transform.position = cameraStartPosition + new Vector3(shake.x, shake.y, 0f);

        if (shakeTimer <= 0f)
        {
            Camera.main.transform.position = cameraStartPosition;
        }
    }

    private void CreateGrid()
    {
        if (gridRoot != null) return;

        GameObject rootObject = new GameObject("Moving Neon Grid");
        gridRoot = rootObject.transform;

        for (int i = -6; i <= 6; i++)
        {
            CreateGridLine(
                "Grid Horizontal " + i,
                new Vector3(-12f, i * gridSpacing, 8f),
                new Vector3(12f, i * gridSpacing, 8f)
            );
        }

        for (int i = -8; i <= 8; i++)
        {
            CreateGridLine(
                "Grid Vertical " + i,
                new Vector3(i * gridSpacing, -7f, 8f),
                new Vector3(i * gridSpacing, 7f, 8f)
            );
        }
    }

    private void CreateGridLine(string lineName, Vector3 start, Vector3 end)
    {
        GameObject lineObject = new GameObject(lineName);
        lineObject.transform.SetParent(gridRoot, false);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.startWidth = 0.025f;
        line.endWidth = 0.025f;
        line.useWorldSpace = false;
        line.material = CreateLineMaterial();
        line.startColor = gridColor;
        line.endColor = gridColor;
        line.sortingOrder = -20;
    }

    private void MoveGrid()
    {
        if (gridRoot == null) return;

        gridOffset -= gridSpeed * Time.deltaTime;

        if (gridOffset <= -gridSpacing)
        {
            gridOffset += gridSpacing;
        }

        gridRoot.position = new Vector3(gridOffset, 0f, 8f);
    }

    private Material CreateLineMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        }

        if (shader == null)
        {
            shader = Shader.Find("Unlit/Color");
        }

        return new Material(shader);
    }
}
