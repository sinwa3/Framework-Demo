using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary> 데모 : URP 설정, 데모 프리팹, 씬 3개, Build Settings를 한 번에 만든다. 메뉴 Demo/데모 만들기 </summary>
public static class DemoBuilder
{
    private const string SettingsFolder = "Assets/Settings";
    private const string DemoFolder = "Assets/Demo";
    private const string SceneFolder = "Assets/Demo/Scenes";
    private const string ResourcesFolder = "Assets/Resources";
    private const string FontPath = "Assets/ThirdParty/Font/Puradak Gentle Gothic SDF.asset";

    private static TMP_FontAsset _font;
    private static int _uiLayer;

    [MenuItem("Demo/데모 만들기")]
    public static void Build()
    {
        _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        _uiLayer = LayerMask.NameToLayer("UI");

        EnsureFolder(SettingsFolder);
        EnsureFolder(SceneFolder);
        EnsureFolder(ResourcesFolder + "/Prefab/Misc");
        EnsureFolder(ResourcesFolder + "/Prefab/UI/PopupUI");

        SetupURP();
        BuildCoinPrefab();
        BuildUpgradePopupPrefab();

        string loadingScene = BuildLoadingScene();
        string demoScene = BuildDemoScene();
        string secondScene = BuildSecondScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(demoScene, true),
            new EditorBuildSettingsScene(loadingScene, true),
            new EditorBuildSettingsScene(secondScene, true),
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!Application.isBatchMode)
        {
            EditorSceneManager.OpenScene(demoScene);
        }

        Debug.Log("[DemoBuilder] 데모 만들기 끝");
    }

    #region ===== URP =====

    private static void SetupURP()
    {
        string pipelinePath = SettingsFolder + "/DemoURP.asset";
        UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);

        if (pipeline == null)
        {
            UniversalRendererData rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, SettingsFolder + "/DemoURP_Renderer.asset");
            ResourceReloader.ReloadAllNullIn(rendererData, "Packages/com.unity.render-pipelines.universal");

            pipeline = UniversalRenderPipelineAsset.Create(rendererData);
            AssetDatabase.CreateAsset(pipeline, pipelinePath);
        }

        GraphicsSettings.defaultRenderPipeline = pipeline;

        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.renderPipeline = pipeline;
        }
    }

    #endregion ===== URP =====

    #region ===== 프리팹 =====

    private static void BuildCoinPrefab()
    {
        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coin.name = "Coin";
        coin.transform.localScale = Vector3.one * 0.6f;
        Object.DestroyImmediate(coin.GetComponent<Collider>());

        string materialPath = DemoFolder + "/Coin.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", new Color(1f, 0.78f, 0.1f));
            AssetDatabase.CreateAsset(material, materialPath);
        }

        coin.GetComponent<MeshRenderer>().sharedMaterial = material;

        // LifetimePoolObj가 Awake에서 PoolObj를 찾아서 둘 다 미리 붙인다
        coin.AddComponent<PoolObj>();
        coin.AddComponent<LifetimePoolObj>();

        SavePrefab(coin, ResourcesFolder + "/Prefab/Misc/Coin.prefab");
    }

    private static void BuildUpgradePopupPrefab()
    {
        GameObject popup = CreateCanvasObject("UpgradePopup");
        popup.AddComponent<UpgradePopup>();

        Image dim = CreateImage("Dim", popup.transform, new Color(0f, 0f, 0f, 0.5f));
        Stretch(dim.rectTransform);

        Image bg = CreateImage("Bg", popup.transform, new Color(0.95f, 0.95f, 0.97f));
        SetRect(bg.rectTransform, Vector2.zero, new Vector2(640f, 420f));

        CreateText("TitleText", bg.transform, "업그레이드", 52, new Vector2(0f, 130f), new Vector2(560f, 80f), Color.black);
        CreateText("PriceText", bg.transform, "0G", 44, new Vector2(0f, 30f), new Vector2(560f, 70f), new Color(0.75f, 0.5f, 0f));
        CreateButton("BuyBtn", bg.transform, "구매", new Vector2(-130f, -120f), new Vector2(220f, 90f));
        CreateButton("CloseBtn", bg.transform, "닫기", new Vector2(130f, -120f), new Vector2(220f, 90f));

        SetLayerRecursive(popup, _uiLayer);
        SavePrefab(popup, ResourcesFolder + "/Prefab/UI/PopupUI/UpgradePopup.prefab");
    }

    #endregion ===== 프리팹 =====

    #region ===== 씬 =====

    private static string BuildDemoScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateMainCamera(new Color(0.12f, 0.14f, 0.2f));
        CreateLight();

        GameObject root = new GameObject("DemoScene");
        root.AddComponent<DemoScene>();

        GameObject hud = CreateCanvasObject("DemoHUD");
        hud.AddComponent<DemoHUD>();

        string[] buttons = { "PopupBtn", "ToastBtn", "TableBtn", "CoinBtn", "GoldBtn", "SceneBtn" };
        string[] labels = { "팝업 열기", "토스트", "테이블 읽기", "코인 (풀)", "골드 +100", "씬 전환" };

        for (int i = 0; i < buttons.Length; i++)
        {
            CreateButton(buttons[i], hud.transform, labels[i], new Vector2(-700f, 330f - i * 125f), new Vector2(360f, 100f));
        }

        TMP_Text gold = CreateText("GoldText", hud.transform, "골드 0", 56, new Vector2(620f, 460f), new Vector2(560f, 90f), Color.white);
        gold.alignment = TextAlignmentOptions.Right;

        TMP_Text info = CreateText("InfoText", hud.transform, "왼쪽 버튼을 눌러 보세요", 40, new Vector2(-80f, 200f), new Vector2(760f, 400f), Color.white);
        info.alignment = TextAlignmentOptions.TopLeft;

        SetLayerRecursive(hud, _uiLayer);

        return SaveScene(scene, "DemoScene");
    }

    private static string BuildSecondScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateMainCamera(new Color(0.18f, 0.12f, 0.2f));

        GameObject root = new GameObject("SecondScene");
        root.AddComponent<SecondScene>();

        GameObject hud = CreateCanvasObject("SecondHUD");
        hud.AddComponent<SecondHUD>();

        CreateText("GoldText", hud.transform, "두 번째 씬", 56, new Vector2(0f, 120f), new Vector2(1200f, 200f), Color.white);
        CreateButton("BackBtn", hud.transform, "돌아가기", new Vector2(0f, -120f), new Vector2(360f, 100f));

        SetLayerRecursive(hud, _uiLayer);

        return SaveScene(scene, "SecondScene");
    }

    private static string BuildLoadingScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateMainCamera(Color.black);

        // LoadingHUD가 FindParent로 LoadingScene을 찾아서 HUD를 씬 루트 자식으로 둔다
        GameObject root = new GameObject("LoadingScene");
        root.AddComponent<LoadingScene>();

        GameObject hud = CreateCanvasObject("LoadingHUD");
        hud.transform.SetParent(root.transform, false);
        hud.AddComponent<LoadingHUD>();

        Image bg = CreateImage("Bg", hud.transform, Color.black);
        Stretch(bg.rectTransform);

        GameObject slider = DefaultControls.CreateSlider(new DefaultControls.Resources());
        slider.name = "LoadingSlider";
        slider.transform.SetParent(hud.transform, false);
        SetRect(slider.GetComponent<RectTransform>(), new Vector2(0f, -300f), new Vector2(1200f, 40f));
        slider.GetComponent<Slider>().interactable = false;

        CreateText("StatusText", hud.transform, "로딩 중", 40, new Vector2(0f, -220f), new Vector2(1200f, 70f), Color.white);
        CreateText("AlertText", hud.transform, "클릭하면 넘어갑니다", 48, new Vector2(0f, -300f), new Vector2(1200f, 80f), Color.white);

        SetLayerRecursive(hud, _uiLayer);

        return SaveScene(scene, "LoadingScene");
    }

    private static void CreateMainCamera(Color background)
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(UniversalAdditionalCameraData));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = background;
        camera.cullingMask = ~(1 << _uiLayer);
    }

    private static void CreateLight()
    {
        GameObject lightObject = new GameObject("Directional Light", typeof(Light));
        lightObject.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
        lightObject.GetComponent<Light>().type = LightType.Directional;
    }

    private static string SaveScene(Scene scene, string sceneName)
    {
        string path = $"{SceneFolder}/{sceneName}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    #endregion ===== 씬 =====

    #region ===== UI 부품 =====

    private static GameObject CreateCanvasObject(string objectName)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        return go;
    }

    private static Image CreateImage(string objectName, Transform parent, Color color)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.color = color;

        return image;
    }

    private static TMP_Text CreateText(string objectName, Transform parent, string text, float size, Vector2 position, Vector2 rectSize, Color color)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();

        if (_font != null)
        {
            tmp.font = _font;
        }

        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        SetRect(tmp.rectTransform, position, rectSize);

        return tmp;
    }

    private static void CreateButton(string objectName, Transform parent, string label, Vector2 position, Vector2 size)
    {
        Image image = CreateImage(objectName, parent, new Color(0.25f, 0.45f, 0.85f));
        image.gameObject.AddComponent<Button>().targetGraphic = image;
        SetRect(image.rectTransform, position, size);

        // 버튼 글자 이름은 Texts enum과 겹치지 않게 Label로 둔다
        TMP_Text text = CreateText("Label", image.transform, label, 40, Vector2.zero, size, Color.white);
        Stretch(text.rectTransform);
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    #endregion ===== UI 부품 =====

    #region ===== 공통 =====

    private static void SavePrefab(GameObject go, string path)
    {
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
    }

    private static void SetLayerRecursive(GameObject go, int layer)
    {
        go.layer = layer;

        foreach (Transform child in go.transform)
        {
            SetLayerRecursive(child.gameObject, layer);
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    #endregion ===== 공통 =====
}
