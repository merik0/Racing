using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>Builds the mobile race HUD and hold controls at runtime.</summary>
[DisallowMultipleComponent]
public class RaceUIBootstrap : MonoBehaviour
{
    private Transform canvasRoot;
    private Text speedText;
    private Text lapText;
    private Text timerText;
    private Text statusText;
    private VehicleController vehicle;
    private RaceProgress progress;
    private float nextRefresh;
    private GameObject pausePanel;
    private GameObject pauseCard;
    private bool isPaused;

    private void Start()
    {
        CreateEventSystem();
        CreateCanvas();
        CreateHudLabels();
        CreateDriveButtons();
        CreatePauseMenu();
    }

    private void Update()
    {
        if (!vehicle)
            vehicle = Object.FindFirstObjectByType<VehicleController>();
        if (!progress)
            progress = Object.FindFirstObjectByType<RaceProgress>();

        if (Time.unscaledTime < nextRefresh)
            return;
        nextRefresh = Time.unscaledTime + 0.1f;

        if (speedText)
            speedText.text = vehicle ? Mathf.RoundToInt(vehicle.SpeedKph).ToString("000") + "\nKM/H" : "---\nKM/H";
        if (lapText && progress)
            lapText.text = "LAP  " + progress.CurrentLap + " / " + progress.TotalLaps;
        if (timerText && progress)
            timerText.text = FormatTime(progress.RaceTime);
        if (statusText && progress)
            statusText.text = progress.StatusMessage;
        else if (statusText && vehicle && statusText.text == "WAITING FOR VEHICLE")
            statusText.text = "RACE READY";
    }

    private void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>())
            return;

        GameObject eventObject = new GameObject("MRK Event System");
        eventObject.AddComponent<EventSystem>();
        eventObject.AddComponent<StandaloneInputModule>();
    }

    private void CreateCanvas()
    {
        GameObject canvasObject = new GameObject("MRK Race HUD", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasRoot = canvasObject.transform;
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
    }

    private void CreateHudLabels()
    {
        CreatePanel("Speed Panel", new Vector2(0.025f, 0.76f), new Vector2(0.195f, 0.96f));
        CreatePanel("Race Info Panel", new Vector2(0.39f, 0.81f), new Vector2(0.61f, 0.98f));
        CreatePanel("Status Panel", new Vector2(0.35f, 0.69f), new Vector2(0.65f, 0.78f));
        CreateMenuButton("CAM", new Vector2(0.83f, 0.88f), new Vector2(0.895f, 0.97f), ResetCamera);
        CreateMenuButton("PAUSE", new Vector2(0.91f, 0.88f), new Vector2(0.975f, 0.97f), TogglePause);

        speedText = CreateText("Speed", new Vector2(0.04f, 0.78f), new Vector2(0.18f, 0.94f),
            62f, TextAnchor.MiddleCenter);
        speedText.fontStyle = FontStyle.Bold;
        lapText = CreateText("Lap", new Vector2(0.42f, 0.90f), new Vector2(0.58f, 0.96f),
            30f, TextAnchor.MiddleCenter);
        timerText = CreateText("Timer", new Vector2(0.42f, 0.83f), new Vector2(0.58f, 0.89f),
            26f, TextAnchor.MiddleCenter);
        statusText = CreateText("Race Status", new Vector2(0.37f, 0.70f), new Vector2(0.63f, 0.77f),
            25f, TextAnchor.MiddleCenter);
        statusText.text = "WAITING FOR VEHICLE";
    }

    private void CreateDriveButtons()
    {
        CreateHoldButton("STEER LEFT", HoldDriveInput.InputType.Left,
            new Vector2(0.035f, 0.05f), new Vector2(0.15f, 0.24f));
        CreateHoldButton("STEER RIGHT", HoldDriveInput.InputType.Right,
            new Vector2(0.17f, 0.05f), new Vector2(0.285f, 0.24f));
        CreateHoldButton("BRAKE", HoldDriveInput.InputType.Brake,
            new Vector2(0.72f, 0.05f), new Vector2(0.835f, 0.24f));
        CreateHoldButton("GAS", HoldDriveInput.InputType.Throttle,
            new Vector2(0.85f, 0.05f), new Vector2(0.965f, 0.29f));
    }

    private void CreatePauseMenu()
    {
        pausePanel = new GameObject("Pause Menu Blocker", typeof(RectTransform), typeof(Image));
        pausePanel.transform.SetParent(canvasRoot, false);
        RectTransform blockerRect = pausePanel.GetComponent<RectTransform>();
        blockerRect.anchorMin = Vector2.zero;
        blockerRect.anchorMax = Vector2.one;
        blockerRect.offsetMin = Vector2.zero;
        blockerRect.offsetMax = Vector2.zero;
        Image blockerImage = pausePanel.GetComponent<Image>();
        blockerImage.color = new Color(0f, 0f, 0f, 0.58f);
        blockerImage.raycastTarget = true;

        pauseCard = new GameObject("Pause Menu Card", typeof(RectTransform), typeof(Image));
        pauseCard.transform.SetParent(pausePanel.transform, false);
        RectTransform panelRect = pauseCard.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.34f, 0.25f);
        panelRect.anchorMax = new Vector2(0.66f, 0.75f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        pauseCard.GetComponent<Image>().color = new Color(0.015f, 0.025f, 0.04f, 0.98f);

        Text title = CreateText("Pause Title", new Vector2(0.39f, 0.62f), new Vector2(0.61f, 0.72f),
            42f, TextAnchor.MiddleCenter);
        title.text = "PAUSED";
        title.transform.SetParent(pauseCard.transform, false);
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.1f, 0.72f);
        titleRect.anchorMax = new Vector2(0.9f, 0.92f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        CreateMenuButton("RESUME", new Vector2(0.40f, 0.48f), new Vector2(0.60f, 0.59f), TogglePause);
        CreateMenuButton("RESTART", new Vector2(0.40f, 0.33f), new Vector2(0.60f, 0.44f), RestartRace);
        SetPauseButtonLayout("RESUME Button", new Vector2(0.18f, 0.43f), new Vector2(0.82f, 0.63f));
        SetPauseButtonLayout("RESTART Button", new Vector2(0.18f, 0.16f), new Vector2(0.82f, 0.36f));
        pausePanel.SetActive(false);
    }

    private void SetPauseButtonLayout(string objectName, Vector2 anchorMin, Vector2 anchorMax)
    {
        Transform buttonTransform = canvasRoot.Find(objectName);
        if (!buttonTransform || !pauseCard)
            return;

        buttonTransform.SetParent(pauseCard.transform, false);
        RectTransform rect = buttonTransform.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void CreateMenuButton(string label, Vector2 anchorMin, Vector2 anchorMax, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(canvasRoot, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.12f, 0.20f, 0.29f, 0.96f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.8f, 0.9f, 1f, 1f);
        colors.pressedColor = new Color(0.35f, 0.72f, 1f, 1f);
        button.colors = colors;

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text), typeof(Outline));
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        Text text = labelObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = label;
        text.fontSize = 27;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.GetComponent<Outline>().effectColor = Color.black;
    }

    private void ResetCamera()
    {
        FollowCamera cameraRig = Object.FindFirstObjectByType<FollowCamera>();
        if (cameraRig)
            cameraRig.ResetCamera();
    }

    private void TogglePause()
    {
        isPaused = !isPaused;
        if (isPaused)
            ClearDriveInputs();
        Time.timeScale = isPaused ? 0f : 1f;
        if (pausePanel)
            pausePanel.SetActive(isPaused);
    }

    private void ClearDriveInputs()
    {
        DriveInputAggregator input = Object.FindFirstObjectByType<DriveInputAggregator>();
        if (!input)
            return;

        input.SetButton(HoldDriveInput.InputType.Left, false);
        input.SetButton(HoldDriveInput.InputType.Right, false);
        input.SetButton(HoldDriveInput.InputType.Throttle, false);
        input.SetButton(HoldDriveInput.InputType.Brake, false);
    }

    private void RestartRace()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void CreatePanel(string objectName, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject panelObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(canvasRoot, false);
        RectTransform rect = panelObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panelObject.GetComponent<Image>().color = new Color(0.015f, 0.025f, 0.04f, 0.72f);
    }

    private Text CreateText(string objectName, Vector2 anchorMin, Vector2 anchorMax,
        float fontSize, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text), typeof(Outline));
        textObject.transform.SetParent(canvasRoot, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        Outline outline = textObject.GetComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    private void CreateHoldButton(string label, HoldDriveInput.InputType inputType,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(HoldDriveInput));
        buttonObject.transform.SetParent(canvasRoot, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.04f, 0.055f, 0.075f, 0.78f);
        Button button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.8f, 0.9f, 1f, 1f);
        colors.pressedColor = new Color(0.35f, 0.72f, 1f, 1f);
        colors.selectedColor = Color.white;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        HoldDriveInput hold = buttonObject.GetComponent<HoldDriveInput>();
        hold.inputType = inputType;

        GameObject captionObject = new GameObject("Label", typeof(RectTransform), typeof(Text), typeof(Outline));
        captionObject.transform.SetParent(buttonObject.transform, false);
        RectTransform captionRect = captionObject.GetComponent<RectTransform>();
        captionRect.anchorMin = Vector2.zero;
        captionRect.anchorMax = Vector2.one;
        captionRect.offsetMin = Vector2.zero;
        captionRect.offsetMax = Vector2.zero;
        Text caption = captionObject.GetComponent<Text>();
        caption.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        caption.text = label;
        caption.fontSize = 24f;
        caption.fontStyle = FontStyle.Bold;
        caption.color = Color.white;
        caption.alignment = TextAnchor.MiddleCenter;
        caption.horizontalOverflow = HorizontalWrapMode.Wrap;
        caption.verticalOverflow = VerticalWrapMode.Overflow;
        caption.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);
        caption.GetComponent<Outline>().effectDistance = new Vector2(1.5f, -1.5f);
    }

    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remainder = seconds - minutes * 60f;
        return minutes.ToString("00") + ":" + remainder.ToString("00.0");
    }
}