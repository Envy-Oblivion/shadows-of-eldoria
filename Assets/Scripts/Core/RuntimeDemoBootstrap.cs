using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RuntimeDemoBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateDemoIfEmpty()
    {
        if (FindObjectOfType<RuntimeDemoBootstrap>() != null) return;
        GameObject root = new GameObject("Eldoria Runtime Demo");
        root.AddComponent<RuntimeDemoBootstrap>();
    }

    private void Start()
    {
        if (FindObjectOfType<PlayerController2D>() != null) return;

        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            camera = cameraObject.AddComponent<Camera>();
        }
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = new Color(0.07f, 0.09f, 0.15f);

        GameObject ground = MakeBox("Forest Ground", new Vector2(0f, -2.5f), new Vector2(30f, 1f), new Color(0.18f, 0.28f, 0.2f), true);
        ground.layer = 8;

        GameObject player = MakeBox("Kael", new Vector2(-3f, -1.1f), new Vector2(0.75f, 1.35f), new Color(0.25f, 0.65f, 0.95f), false);
        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 3f;
        player.AddComponent<BoxCollider2D>();
        PlayerController2D controller = player.AddComponent<PlayerController2D>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<ExperienceSystem>();
        player.AddComponent<InventorySystem>();
        player.AddComponent<QuestSystem>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();

        Transform groundCheck = new GameObject("GroundCheck").transform;
        groundCheck.SetParent(player.transform);
        groundCheck.localPosition = new Vector3(0f, -0.72f, 0f);
        SetField(controller, "groundCheck", groundCheck);
        SetField(controller, "groundLayer", (LayerMask)(1 << 8));

        Transform attackPoint = new GameObject("AttackPoint").transform;
        attackPoint.SetParent(player.transform);
        attackPoint.localPosition = new Vector3(0.65f, 0f, 0f);
        SetField(combat, "attackPoint", attackPoint);
        SetField(combat, "enemyLayers", (LayerMask)(1 << 9));

        GameObject enemy = MakeBox("Forest Slime", new Vector2(3f, -1.5f), new Vector2(0.9f, 0.8f), new Color(0.35f, 0.85f, 0.45f), false);
        enemy.layer = 9;
        Rigidbody2D enemyBody = enemy.AddComponent<Rigidbody2D>();
        enemyBody.freezeRotation = true;
        enemyBody.gravityScale = 3f;
        enemy.AddComponent<BoxCollider2D>();
        enemy.AddComponent<EnemyHealth>();
        enemy.AddComponent<EnemyAI>();

        GameObject pickup = MakeBox("Moon Herb", new Vector2(0f, -1.4f), new Vector2(0.35f, 0.35f), new Color(0.85f, 0.45f, 0.95f), false);
        CircleCollider2D pickupCollider = pickup.AddComponent<CircleCollider2D>();
        pickupCollider.isTrigger = true;
        pickup.AddComponent<WorldPickup>();

        CameraFollow2D follow = camera.GetComponent<CameraFollow2D>();
        if (follow == null) follow = camera.gameObject.AddComponent<CameraFollow2D>();
        follow.SetTarget(player.transform);

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        CreateMobileUI(controller, combat, player.GetComponent<PlayerHealth>());
        Debug.Log("SHADOWS OF ELDORIA demo initialized. Move with keyboard or touch controls.");
    }

    private GameObject MakeBox(string objectName, Vector2 position, Vector2 size, Color color, bool staticBody)
    {
        GameObject obj = new GameObject(objectName);
        obj.transform.position = position;
        obj.transform.localScale = size;
        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateWhiteSprite();
        renderer.color = color;
        if (staticBody) obj.AddComponent<BoxCollider2D>();
        return obj;
    }

    private Sprite CreateWhiteSprite()
    {
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
    }

    private void CreateMobileUI(PlayerController2D player, PlayerCombat combat, PlayerHealth health)
    {
        GameObject canvasObject = new GameObject("Mobile Controls", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject joystick = MakeUIElement("Joystick", canvas.transform, new Vector2(0f, 0f), new Vector2(220f, 220f), new Vector2(0.12f, 0.18f));
        Image baseImage = joystick.AddComponent<Image>();
        baseImage.color = new Color(1f, 1f, 1f, 0.18f);
        GameObject handle = MakeUIElement("Handle", joystick.transform, Vector2.zero, new Vector2(90f, 90f), new Vector2(0.5f, 0.5f));
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(1f, 1f, 1f, 0.55f);
        VirtualJoystick virtualJoystick = joystick.AddComponent<VirtualJoystick>();
        SetField(virtualJoystick, "handle", handle.GetComponent<RectTransform>());
        virtualJoystick.SetPlayer(player);

        CreateButton(canvas.transform, "ATTACK", new Vector2(0.88f, 0.2f), () => combat.Attack());
        CreateButton(canvas.transform, "JUMP", new Vector2(0.78f, 0.36f), () => player.Jump());
        CreateButton(canvas.transform, "DODGE", new Vector2(0.91f, 0.43f), () => player.Dodge());
        CreateButton(canvas.transform, "SAVE", new Vector2(0.93f, 0.9f), () => GetComponent<SaveSystem>()?.SaveGame());
        CreateButton(canvas.transform, "LOAD", new Vector2(0.82f, 0.9f), () => GetComponent<SaveSystem>()?.LoadGameAndApply());
        SaveSystem saveSystem = gameObject.AddComponent<SaveSystem>();
        if (saveSystem.HasSave()) saveSystem.LoadGameAndApply();
    }

    private GameObject MakeUIElement(string objectName, Transform parent, Vector2 anchoredPosition, Vector2 size, Vector2 anchor)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return obj;
    }

    private void CreateButton(Transform parent, string caption, Vector2 anchor, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = MakeUIElement(caption + " Button", parent, Vector2.zero, new Vector2(150f, 150f), anchor);
        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.12f, 0.16f, 0.24f, 0.82f);
        Button button = obj.AddComponent<Button>();
        button.onClick.AddListener(action);

        GameObject labelObject = MakeUIElement("Label", obj.transform, Vector2.zero, new Vector2(140f, 60f), new Vector2(0.5f, 0.5f));
        Text label = labelObject.AddComponent<Text>();
        label.text = caption;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.resizeTextForBestFit = true;
    }

    private void SetField<T>(object target, string fieldName, T value)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (field != null) field.SetValue(target, value);
    }
}