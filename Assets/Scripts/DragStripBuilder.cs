using UnityEngine;

/// <summary>
/// Builds the visible strip the shipped scene lacked: ground, a quarter-mile
/// strip, centre line, start/finish lines and a simple box car body, all
/// from primitives, so the smallest drivable proof is visible the first time
/// the scene is played. Only builds what is missing: if the scene already
/// has start/finish markers or a car mesh, those are left alone.
/// The art is placeholder primitives on purpose — real car/strip art comes
/// after the driving loop is proven, not before.
/// Also builds a visible 3D Christmas tree beside the start line (three
/// amber lights and one green light) whose lights follow the RaceManager
/// state, so the launch sequence is visible in the scene, not just in the
/// HUD text.
/// </summary>
public class DragStripBuilder : MonoBehaviour
{
    public RaceManager raceManager;
    public CarController car;

    private Material[] _treeAmberMaterials;
    private Material _treeGreenMaterial;

    private Transform _camera;
    private Camera _cam;
    private bool _sunCreated = false;

    private void Awake()
    {
        if (raceManager == null) raceManager = GetComponent<RaceManager>();
        if (car == null) car = GetComponent<CarController>();
        if (raceManager == null) return;

        float length = raceManager.stripLengthMeters;
        Vector3 start = raceManager.StartPosition;
        float midZ = start.z + length * 0.5f;

        // Ground, then the asphalt strip, then a centre line.
        Box("Ground", new Vector3(220f, 0.1f, length + 120f), new Vector3(start.x, -0.06f, midZ), new Color(0.23f, 0.32f, 0.20f));
        Box("Strip", new Vector3(10f, 0.1f, length), new Vector3(start.x, 0f, midZ), new Color(0.13f, 0.13f, 0.14f));
        RemoveCollider(Box("CentreLine", new Vector3(0.15f, 0.02f, length), new Vector3(start.x, 0.06f, midZ), Color.white));

        BuildCarBody();
        if (raceManager.startLine == null) raceManager.startLine = Marker("StartLine", new Vector3(start.x, 0f, start.z), Color.white);
        if (raceManager.finishLine == null) raceManager.finishLine = Marker("FinishLine", new Vector3(start.x, 0f, start.z + length), new Color(1f, 0.55f, 0.1f));

        BuildChristmasTree(start);
        BuildCameraAndLight();
    }

    private void Update()
    {
        if (raceManager == null || _treeAmberMaterials == null || _treeGreenMaterial == null) return;

        var state = raceManager.state;
        for (int i = 0; i < _treeAmberMaterials.Length; i++)
        {
            bool lit = state == RaceManager.RaceState.Tree && raceManager.treeLightsLit > i;
            SetLight(_treeAmberMaterials[i], lit ? new Color(1f, 0.75f, 0f) : Color.gray);
        }

        Color green = Color.gray;
        if (state == RaceManager.RaceState.Running) green = Color.green;
        else if (state == RaceManager.RaceState.FalseStart) green = Color.red;
        SetLight(_treeGreenMaterial, green);
    }

    private void LateUpdate()
    {
        if (_camera != null && car != null)
        {
            _camera.position = car.transform.position + new Vector3(0f, 5.5f, -11f);
            _camera.LookAt(car.transform.position + new Vector3(0f, 1.5f, 12f));
            // FOV kick with speed: 60 at standstill, 70 at top speed.
            if (_cam != null)
            {
                float speedFactor = Mathf.Clamp01(car.speedKmh / 246f);
                float targetFov = 60f + speedFactor * 10f;
                _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFov, 5f * Time.deltaTime);
            }
        }
    }

    private void BuildCameraAndLight()
    {
        Camera existingCamera = FindObjectOfType<Camera>();

        if (existingCamera != null)
        {
            _camera = existingCamera.transform;
            _cam = existingCamera;
            if (existingCamera.GetComponent<AudioListener>() == null)
                existingCamera.gameObject.AddComponent<AudioListener>();
        }
        else
        {
            GameObject cameraObj = new GameObject("ChaseCamera");
            Camera cam = cameraObj.AddComponent<Camera>();
            _cam = cam;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1200f;
            cameraObj.tag = "MainCamera";
            cameraObj.AddComponent<AudioListener>();

            _camera = cameraObj.transform;
        }

        if (!_sunCreated)
        {
            GameObject sunObj = new GameObject("Sun");
            Light light = sunObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.0f;
            sunObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            _sunCreated = true;
        }
    }

    private void BuildChristmasTree(Vector3 start)
    {
        // Pole beside the start line, off the strip so the car never hits it.
        float x = start.x + 7f;
        float z = start.z;
        RemoveCollider(Box("ChristmasTreePole", new Vector3(0.25f, 3.4f, 0.25f), new Vector3(x, 1.7f, z), new Color(0.2f, 0.2f, 0.2f)));

        _treeAmberMaterials = new Material[3];
        for (int i = 0; i < 3; i++)
        {
            var light = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            light.name = $"TreeLight{i + 1} (amber)";
            light.transform.position = new Vector3(x, 3f - i * 0.7f, z + 0.2f);
            light.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            RemoveCollider(light);
            _treeAmberMaterials[i] = light.GetComponent<Renderer>().material;
            SetLight(_treeAmberMaterials[i], Color.gray);
        }

        var green = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        green.name = "TreeLightGreen";
        green.transform.position = new Vector3(x, 0.8f, z + 0.2f);
        green.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
        RemoveCollider(green);
        _treeGreenMaterial = green.GetComponent<Renderer>().material;
        SetLight(_treeGreenMaterial, Color.gray);
    }

    private static void SetLight(Material material, Color color)
    {
        if (material == null) return;
        material.color = color;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EMISSION", color);
    }

    private void BuildCarBody()
    {
        if (car == null) return;
        // A mesh added later in the editor wins: do not stack a box on it.
        if (car.GetComponentInChildren<Renderer>() != null) return;

        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "CarBody (placeholder)";
        body.transform.SetParent(car.transform, false);
        body.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        body.transform.localScale = new Vector3(2f, 0.6f, 4.5f);
        body.GetComponent<Renderer>().material.color = new Color(0.75f, 0.15f, 0.15f);

        var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "CarCabin (placeholder)";
        cabin.transform.SetParent(car.transform, false);
        cabin.transform.localPosition = new Vector3(0f, 1f, -0.3f);
        cabin.transform.localScale = new Vector3(1.7f, 0.5f, 2f);
        cabin.GetComponent<Renderer>().material.color = new Color(0.1f, 0.1f, 0.12f);
    }

    private static Transform Marker(string name, Vector3 position, Color color)
    {
        var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = name;
        line.transform.position = new Vector3(position.x, 0.06f, position.z);
        line.transform.localScale = new Vector3(10f, 0.02f, 0.5f);
        RemoveCollider(line);
        line.GetComponent<Renderer>().material.color = color;
        return line.transform;
    }

    private static void RemoveCollider(GameObject go)
    {
        var collider = go.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private static GameObject Box(string name, Vector3 scale, Vector3 position, Color color)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.position = position;
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().material.color = color;
        return box;
    }
}
