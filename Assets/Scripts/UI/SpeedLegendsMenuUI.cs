using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SpeedLegends
{
    public sealed class SpeedLegendsMenuUI : MonoBehaviour
    {
        [SerializeField] private VehicleCatalog catalog;
        [SerializeField] private SpeedLegendsBootstrap bootstrap;
        [SerializeField] private VehicleCameraRig cameraRig;
        private Canvas canvas;
        private GameObject mainPanel, garagePanel, hudPanel, resultsPanel;
        private Text titleText, carNameText, specsText, speedText, nitroText, countdownText, steeringModeText, sensitivityText, resultTimeText;
        private float goMessageUntil;
        private GameObject preview;
        private int selectedIndex;
        private MobileButtonInput mobileInput;
        private VehicleInput currentVehicleInput;
        private RaceEventController raceController;
        private RaceRouteManager routeManager;
        private bool resultsShown;

        private void Start()
        {
            BuildInterface();
            raceController = FindObjectOfType<RaceEventController>();
            routeManager = FindObjectOfType<RaceRouteManager>();
            if (raceController != null) raceController.CountdownTick += HandleCountdownTick;
            ShowMain();
        }

        private void Update()
        {
            if (preview != null) preview.transform.Rotate(Vector3.up, 22f * Time.unscaledDeltaTime, Space.World);
            if (speedText != null && bootstrap != null)
                speedText.text = bootstrap.CurrentSpeedKph.ToString("0") + " KM/H";
            if (nitroText != null && bootstrap != null)
            {
                int energy = Mathf.RoundToInt(bootstrap.CurrentNitroEnergy01 * 100f);
                nitroText.text = "NITRO " + energy + "%" + (bootstrap.CurrentNitroBoosting ? "  BOOST" : "");
            }
            if (countdownText != null && raceController != null && raceController.State == RaceEventController.RaceState.Racing && Time.unscaledTime > goMessageUntil)
                countdownText.gameObject.SetActive(false);
            if (currentVehicleInput != null)
            {
                if (steeringModeText != null) steeringModeText.text = currentVehicleInput.TiltEnabled ? "STEERING: TILT" : "STEERING: TOUCH";
                if (sensitivityText != null) sensitivityText.text = "SENS " + currentVehicleInput.Sensitivity.ToString("0.00");
            }

            if (raceController != null && raceController.State == RaceEventController.RaceState.Finished && !resultsShown)
            {
                resultsShown = true;
                Time.timeScale = 0f;
                hudPanel.SetActive(false);
                resultTimeText.text = "YOUR TIME\n" + raceController.ElapsedSeconds.ToString("0.00") + " SECONDS";
                resultsPanel.SetActive(true);
            }
        }

        private void BuildInterface()
        {
            var canvasObject = new GameObject("Speed Legends UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            mainPanel = Panel("Main Menu", new Color(.025f,.035f,.06f,.88f));
            titleText = Label(mainPanel.transform, "SPEED LEGENDS", 72, new Vector2(0, .76f), new Vector2(1, .96f));
            Button(mainPanel.transform, "FREE DRIVE", new Vector2(0, .62f), () => StartDrive(), new Vector2(500,75));
            Button(mainPanel.transform, "GARAGE", new Vector2(0, .50f), () => ShowGarage(), new Vector2(500,75));
            Button(mainPanel.transform, "RACE 1 - ALPINE SPRINT", new Vector2(0, .38f), () => StartRace(0), new Vector2(500,75));
            Button(mainPanel.transform, "RACE 2 - FOREST S-CURVE", new Vector2(0, .26f), () => StartRace(1), new Vector2(500,75));
            Button(mainPanel.transform, "RACE 3 - RIDGE CHALLENGE", new Vector2(0, .14f), () => StartRace(2), new Vector2(500,75));
            Button(mainPanel.transform, "QUIT", new Vector2(0, .02f), () => bootstrap.ExitGame(), new Vector2(500,75));

            garagePanel = Panel("Garage", new Color(.025f,.035f,.06f,.58f));
            Label(garagePanel.transform, "SELECT YOUR CAR", 48, new Vector2(.1f,.82f), new Vector2(.9f,.94f));
            carNameText = Label(garagePanel.transform, "", 42, new Vector2(.1f,.62f), new Vector2(.9f,.76f));
            specsText = Label(garagePanel.transform, "", 26, new Vector2(.1f,.48f), new Vector2(.9f,.60f));
            Button(garagePanel.transform, "< PREVIOUS", new Vector2(.25f,.27f), PreviousCar);
            Button(garagePanel.transform, "NEXT >", new Vector2(.75f,.27f), NextCar);
            Button(garagePanel.transform, "DRIVE THIS CAR", new Vector2(.5f,.12f), ConfirmCar);
            Button(garagePanel.transform, "BACK", new Vector2(.08f,.08f), ShowMain, new Vector2(.15f,.08f));

            hudPanel = Panel("Driving HUD", new Color(0,0,0,0));
            speedText = Label(hudPanel.transform, "0 KM/H", 38, new Vector2(.36f,.86f), new Vector2(.64f,.98f));
            nitroText = Label(hudPanel.transform, "NITRO 100%", 22, new Vector2(.68f,.90f), new Vector2(.92f,.97f));
            countdownText = Label(hudPanel.transform, "", 76, new Vector2(.35f,.40f), new Vector2(.65f,.65f));
            countdownText.gameObject.SetActive(false);
            HoldButton(hudPanel.transform, "BRAKE", new Vector2(.12f,.18f), "Brake", new Vector2(.17f,.16f));
            HoldButton(hudPanel.transform, "GAS", new Vector2(.87f,.18f), "Throttle", new Vector2(.17f,.16f));
            HoldButton(hudPanel.transform, "NITRO", new Vector2(.87f,.38f), "Nitro", new Vector2(.17f,.12f));
            HoldButton(hudPanel.transform, "◀", new Vector2(.32f,.18f), "Left", new Vector2(.13f,.16f));
            HoldButton(hudPanel.transform, "▶", new Vector2(.48f,.18f), "Right", new Vector2(.13f,.16f));
            Button(hudPanel.transform, "CAMERA", new Vector2(.5f,.9f), () => { if(cameraRig!=null) cameraRig.NextCamera(); }, new Vector2(.16f,.1f));
            Button(hudPanel.transform, "MENU", new Vector2(.1f,.9f), ShowMain, new Vector2(.16f,.1f));
            steeringModeText = Label(hudPanel.transform, "STEERING: TILT", 20, new Vector2(.68f,.78f), new Vector2(.9f,.86f));
            sensitivityText = Label(hudPanel.transform, "SENS 1.50", 20, new Vector2(.68f,.70f), new Vector2(.9f,.78f));
            Button(hudPanel.transform, "MODE", new Vector2(.77f,.62f), ToggleSteeringMode, new Vector2(170,65));
            Button(hudPanel.transform, "SENS −", new Vector2(.68f,.52f), DecreaseSensitivity, new Vector2(150,60));
            Button(hudPanel.transform, "SENS +", new Vector2(.86f,.52f), IncreaseSensitivity, new Vector2(150,60));
            Button(hudPanel.transform, "CALIBRATE", new Vector2(.77f,.43f), CalibrateTilt, new Vector2(220,60));

            resultsPanel = Panel("Race Results", new Color(.015f,.025f,.045f,.94f));
            Label(resultsPanel.transform, "RACE COMPLETE", 64, new Vector2(.1f,.62f), new Vector2(.9f,.82f));
            resultTimeText = Label(resultsPanel.transform, "YOUR TIME\n0.00 SECONDS", 38, new Vector2(.2f,.40f), new Vector2(.8f,.60f));
            Button(resultsPanel.transform, "RETURN TO MENU", new Vector2(.5f,.22f), ShowMain, new Vector2(500,120));
            resultsPanel.SetActive(false);
        }

        private GameObject Panel(string name, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvas.transform, false);
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private Text Label(Transform parent, string value, int size, Vector2 min, Vector2 max)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin=min; rect.anchorMax=max;
            rect.offsetMin=Vector2.zero; rect.offsetMax=Vector2.zero;
            var text = go.GetComponent<Text>();
            text.text=value; text.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize=size; text.alignment=TextAnchor.MiddleCenter; text.color=Color.white;
            text.resizeTextForBestFit=true; text.resizeTextMinSize=16; text.resizeTextMaxSize=size;
            return text;
        }

        private void Button(Transform parent, string caption, Vector2 center, UnityEngine.Events.UnityAction action, Vector2? size=null)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=center; rect.anchorMax=center;
            rect.sizeDelta=size ?? new Vector2(440,110);
            var image=go.GetComponent<Image>(); image.color=new Color(.72f,.48f,.12f,.96f);
            var button=go.GetComponent<Button>(); button.targetGraphic=image; button.onClick.AddListener(action);
            Label(go.transform,caption,26,Vector2.zero,Vector2.one);
        }

        private void HoldButton(Transform parent, string caption, Vector2 center, string control, Vector2 size)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=center; rect.anchorMax=center; rect.sizeDelta=size;
            var image=go.GetComponent<Image>(); image.color=new Color(.72f,.48f,.12f,.96f);
            var button=go.GetComponent<Button>(); button.targetGraphic=image;
            Label(go.transform,caption,24,Vector2.zero,Vector2.one);
            var trigger=go.GetComponent<EventTrigger>();
            AddTrigger(trigger, EventTriggerType.PointerDown, () => SetControl(control,true));
            AddTrigger(trigger, EventTriggerType.PointerUp, () => SetControl(control,false));
            AddTrigger(trigger, EventTriggerType.PointerExit, () => SetControl(control,false));
        }

        private void AddTrigger(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction action)
        {
            var entry=new EventTrigger.Entry { eventID=type };
            entry.callback.AddListener(_ => action());
            trigger.triggers.Add(entry);
        }

        private void SetControl(string control, bool pressed)
        {
            if(mobileInput==null)return;
            if(control=="Throttle"){if(pressed)mobileInput.ThrottleDown();else mobileInput.ThrottleUp();}
            if(control=="Brake"){if(pressed)mobileInput.BrakeDown();else mobileInput.BrakeUp();}
            if(control=="Nitro"){if(pressed)mobileInput.NitroDown();else mobileInput.NitroUp();}
            if(control=="Left"){if(pressed)mobileInput.SteerLeftDown();else mobileInput.SteerUp();}
            if(control=="Right"){if(pressed)mobileInput.SteerRightDown();else mobileInput.SteerUp();}
        }

        private void ToggleSteeringMode(){if(mobileInput!=null)mobileInput.ToggleSteeringMode();}
        private void IncreaseSensitivity(){if(mobileInput!=null)mobileInput.IncreaseSensitivity();}
        private void DecreaseSensitivity(){if(mobileInput!=null)mobileInput.DecreaseSensitivity();}
        private void CalibrateTilt(){if(mobileInput!=null)mobileInput.CalibrateTilt();}

        private void ShowMain()
        {
            if (raceController == null) raceController = FindObjectOfType<RaceEventController>();
            if (raceController != null) raceController.ResetRace();
            if (countdownText != null) countdownText.gameObject.SetActive(false);
            Time.timeScale = 0f;
            resultsShown = false;
            mainPanel.SetActive(true); garagePanel.SetActive(false); hudPanel.SetActive(false);
            if (resultsPanel != null) resultsPanel.SetActive(false);
            if (preview != null) preview.SetActive(false);
        }
        private void ShowGarage()
        {
            mainPanel.SetActive(false);
            garagePanel.SetActive(true);
            hudPanel.SetActive(false);
            if (resultsPanel != null) resultsPanel.SetActive(false);
            RefreshGarage();
        }
        private void RefreshGarage()
        {
            var def=catalog==null?null:catalog.Get(selectedIndex);
            if(def==null){carNameText.text="GARAGE NOT READY";specsText.text="Generate the 10-car catalog in Unity.";return;}
            carNameText.text=def.displayName;
            specsText.text="TOP SPEED  "+def.maxSpeedKph.ToString("0")+" KM/H     ACCELERATION  "+def.accelerationForce.ToString("0")+"     HANDLING  "+def.handling.ToString("0.0");
            if(preview!=null)Destroy(preview);
            Camera viewCamera=Camera.main;
            Vector3 previewPosition=viewCamera==null?new Vector3(0f,1f,6f):viewCamera.transform.position+viewCamera.transform.forward*7f+Vector3.down*1.1f;
            Quaternion previewRotation=viewCamera==null?Quaternion.identity:viewCamera.transform.rotation;
            preview=Instantiate(def.prefab,previewPosition,previewRotation);
            preview.name = def.displayName + " Garage Preview";
            preview.transform.localScale=Vector3.one;
            foreach(var component in preview.GetComponentsInChildren<ArcadeVehicleController>())Destroy(component);
            foreach(var component in preview.GetComponentsInChildren<NitroController>())Destroy(component);
            foreach(var component in preview.GetComponentsInChildren<VehicleInput>())Destroy(component);
            foreach(var component in preview.GetComponentsInChildren<MobileButtonInput>())Destroy(component);
            foreach(var component in preview.GetComponentsInChildren<Rigidbody>())Destroy(component);
            foreach(var component in preview.GetComponentsInChildren<Collider>())Destroy(component);
        }
        private void NextCar(){if(catalog==null||catalog.Count==0)return;selectedIndex=(selectedIndex+1)%catalog.Count;RefreshGarage();}
        private void PreviousCar(){if(catalog==null||catalog.Count==0)return;selectedIndex=(selectedIndex-1+catalog.Count)%catalog.Count;RefreshGarage();}
        private void ConfirmCar()
        {
            var def=catalog==null?null:catalog.Get(selectedIndex);
            if(def==null)return;
            bootstrap.SetSelectedVehicle(def.prefab);
            StartDrive();
        }
        private void StartDrive()
        {
            Time.timeScale = 1f;
            if(preview!=null)preview.SetActive(false);
            bootstrap.StartFreeDrive();
            resultsShown = false;
            if (resultsPanel != null) resultsPanel.SetActive(false);
            mainPanel.SetActive(false);garagePanel.SetActive(false);hudPanel.SetActive(true);
            mobileInput=bootstrap.CurrentMobileInput;
            currentVehicleInput=mobileInput==null?null:mobileInput.GetComponent<VehicleInput>();
            if(currentVehicleInput!=null)currentVehicleInput.CalibrateTilt();
        }
        private void OnDestroy()
        {
            if (raceController != null) raceController.CountdownTick -= HandleCountdownTick;
            Time.timeScale = 1f;
        }

        private void HandleCountdownTick(int value)
        {
            if (countdownText == null) return;
            countdownText.gameObject.SetActive(true);
            countdownText.text = value == 0 ? "GO!" : value.ToString();
            if (value == 0) goMessageUntil = Time.unscaledTime + 0.9f;
        }

        private void StartRace(int routeIndex)
        {
            StartDrive();
            raceController=FindObjectOfType<RaceEventController>();
            routeManager=FindObjectOfType<RaceRouteManager>();
            if (routeManager != null) routeManager.SelectRoute(routeIndex);
            if(raceController!=null)
            {
                resultsShown = false;
                if (countdownText != null) countdownText.gameObject.SetActive(false);
                raceController.BeginRace();
            }
        }
    }
}