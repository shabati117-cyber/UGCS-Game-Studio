using UGCS.UI;
using UGCS.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UGCS.Editor
{
    /// <summary>Creates a functional starter touch HUD in the currently open scene.</summary>
    public static class UGCSMobileHudBuilder
    {
        [MenuItem("UGCS/Scene/Create Mobile Driving HUD")]
        public static void CreateMobileHud()
        {
            Canvas existing = Object.FindObjectOfType<Canvas>();
            if (existing != null && existing.name == "UGCS_MobileDriveHUD")
            {
                Selection.activeGameObject = existing.gameObject;
                EditorGUIUtility.PingObject(existing);
                return;
            }

            GameObject canvasObject = new GameObject(
                "UGCS_MobileDriveHUD",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create UGCS Mobile HUD");

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            EnsureEventSystem();

            UGCSVehiclesSelection selection = Object.FindObjectOfType<UGCSVehiclesSelection>();
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                cameraObject.tag = "MainCamera";
                Undo.RegisterCreatedObjectUndo(cameraObject, "Create UGCS Main Camera");
                mainCamera = cameraObject.GetComponent<Camera>();
            }

            UGCSVehicleCameraRig cameraRig = mainCamera.GetComponent<UGCSVehicleCameraRig>();
            if (cameraRig == null)
                cameraRig = Undo.AddComponent<UGCSVehicleCameraRig>(mainCamera.gameObject);

            Text speed = CreateText(canvasObject.transform, "SpeedReadout", "0 km/h",
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 86f), new Vector2(260f, 72f), 38);

            GameObject binderObject = new GameObject("HUD_Binder", typeof(UGCSMobileDriveHudBinder));
            Undo.RegisterCreatedObjectUndo(binderObject, "Create UGCS HUD Binder");
            SerializedObject binder = new SerializedObject(binderObject.GetComponent<UGCSMobileDriveHudBinder>());
            binder.FindProperty("vehicleSelection").objectReferenceValue = selection;
            binder.FindProperty("cameraRig").objectReferenceValue = cameraRig;
            binder.FindProperty("speedLabel").objectReferenceValue = speed;
            binder.FindProperty("driveButtons").arraySize = 5;

            string[] names = { "SteerLeft", "SteerRight", "Throttle", "Brake", "Handbrake" };
            string[] labels = { "◀", "▶", "تسارع", "فرامل", "يدوية" };
            UGCSMobileDriveButton.DriveButtonAction[] actions =
            {
                UGCSMobileDriveButton.DriveButtonAction.SteerLeft,
                UGCSMobileDriveButton.DriveButtonAction.SteerRight,
                UGCSMobileDriveButton.DriveButtonAction.Throttle,
                UGCSMobileDriveButton.DriveButtonAction.Brake,
                UGCSMobileDriveButton.DriveButtonAction.Handbrake
            };

            Vector2[] anchors =
            {
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f)
            };
            Vector2[] positions =
            {
                new Vector2(115f, 145f), new Vector2(285f, 145f),
                new Vector2(-300f, 150f), new Vector2(-130f, 150f), new Vector2(-215f, 300f)
            };
            Vector2[] sizes =
            {
                new Vector2(130f, 115f), new Vector2(130f, 115f),
                new Vector2(145f, 125f), new Vector2(145f, 125f), new Vector2(145f, 105f)
            };

            for (int i = 0; i < names.Length; i++)
            {
                GameObject control = CreateButton(canvasObject.transform, names[i], labels[i],
                    anchors[i], positions[i], sizes[i]);
                UGCSMobileDriveButton driveButton = Undo.AddComponent<UGCSMobileDriveButton>(control);
                SerializedObject buttonSerialized = new SerializedObject(driveButton);
                buttonSerialized.FindProperty("action").enumValueIndex = (int)actions[i];
                buttonSerialized.ApplyModifiedPropertiesWithoutUndo();
                binder.FindProperty("driveButtons").GetArrayElementAtIndex(i).objectReferenceValue = driveButton;
            }

            binder.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = canvasObject;
            Debug.Log("UGCS mobile HUD created. Assign a vehicle selection service and authored camera anchors, then save the scene.");
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            GameObject eventSystem = new GameObject("EventSystem",
                typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(eventSystem, "Create UGCS EventSystem");
        }

        private static GameObject CreateButton(Transform parent, string objectName, string label,
            Vector2 anchor, Vector2 position, Vector2 size)
        {
            GameObject buttonObject = new GameObject(objectName,
                typeof(RectTransform), typeof(Image), typeof(Button));
            Undo.RegisterCreatedObjectUndo(buttonObject, "Create UGCS HUD Button");
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.04f, 0.13f, 0.16f, 0.78f);
            buttonObject.GetComponent<Button>().targetGraphic = image;

            Text text = CreateText(buttonObject.transform, "Label", label,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, 27);
            text.rectTransform.offsetMin = Vector2.zero;
            text.rectTransform.offsetMax = Vector2.zero;
            text.color = Color.white;
            return buttonObject;
        }

        private static Text CreateText(Transform parent, string objectName, string value,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivotMin, Vector2 pivotMax,
            Vector2 position, Vector2 size, int fontSize)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            Undo.RegisterCreatedObjectUndo(textObject, "Create UGCS HUD Text");
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivotMin;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }
    }
}
