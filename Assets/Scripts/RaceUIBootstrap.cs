using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Builds the mobile race HUD and hold controls at runtime.</summary>
[DisallowMultipleComponent]
public class RaceUIBootstrap : MonoBehaviour
{
    private Transform canvasRoot;
    private TMP_Text speedText;
    private TMP_Text lapText;
    private TMP_Text timerText;
    private TMP_Text statusText;
    private VehicleController vehicle;
    private RaceProgress progress;
    private float nextRefresh;

    private void Start()
    {
        CreateEventSystem();
        CreateCanvas();
        CreateHudLabels();
        CreateDriveButtons();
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
        if (statusText && progress && progress.RaceFinished)
            statusText.text = "FINISH!";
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
        if (!TMP_Settings.defaultFontAsset)
            TMP_Settings.defaultFontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
    }

    private void CreateHudLabels()
    {
        speedText = CreateText("Speed", new Vector2(0.04f, 0.94f), new Vector2(0.18f, 0.78f),
            62f, TextAlignmentOptions.Center);
        speedText.fontStyle = FontStyles.Bold;
        lapText = CreateText("Lap", new Vector2(0.42f, 0.96f), new Vector2(0.58f, 0.90f),
            30f, TextAlignmentOptions.Center);
        timerText = CreateText("Timer", new Vector2(0.42f, 0.89f), new Vector2(0.58f, 0.83f),
            26f, TextAlignmentOptions.Center);
        statusText = CreateText("Race Status", new Vector2(0.38f, 0.78f), new Vector2(0.62f, 0.72f),
            25f, TextAlignmentOptions.Center);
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

    private TMP_Text CreateText(string objectName, Vector2 anchorMin, Vector2 anchorMax,
        float fontSize, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(canvasRoot, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.enableWordWrapping = false;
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
        image.color = new Color(0.04f, 0.055f, 0.075f, 0.68f);
        Button button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.ColorTint;

        HoldDriveInput hold = buttonObject.GetComponent<HoldDriveInput>();
        hold.inputType = inputType;

        GameObject captionObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        captionObject.transform.SetParent(buttonObject.transform, false);
        RectTransform captionRect = captionObject.GetComponent<RectTransform>();
        captionRect.anchorMin = Vector2.zero;
        captionRect.anchorMax = Vector2.one;
        captionRect.offsetMin = Vector2.zero;
        captionRect.offsetMax = Vector2.zero;
        TMP_Text caption = captionObject.GetComponent<TMP_Text>();
        caption.font = TMP_Settings.defaultFontAsset;
        caption.text = label;
        caption.fontSize = 24f;
        caption.fontStyle = FontStyles.Bold;
        caption.color = Color.white;
        caption.alignment = TextAlignmentOptions.Center;
        caption.enableWordWrapping = true;
    }

    private string FormatTime(float seconds)
    {
        int minutes = Mathf.FloorToInt(seconds / 60f);
        float remainder = seconds - minutes * 60f;
        return minutes.ToString("00") + ":" + remainder.ToString("00.0");
    }
}
