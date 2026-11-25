using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CalendarClockBuilder
{
    static Material wood, dark, paper, blue, red, gold, silver;

    [MenuItem("Tools/Takvim ve Saati Olustur")]
    public static void Build()
    {
        wood = MakeMat("Masa Ahşabı", new Color(0.48f, 0.28f, 0.14f));
        dark = MakeMat("Koyu Gövde", new Color(0.12f, 0.14f, 0.17f));
        paper = MakeMat("Takvim Kağıdı", new Color(0.96f, 0.94f, 0.86f));
        blue = MakeMat("Mavi", new Color(0.12f, 0.34f, 0.70f));
        red = MakeMat("Kırmızı", new Color(0.75f, 0.16f, 0.12f));
        gold = MakeMat("Altın", new Color(0.86f, 0.62f, 0.18f));
        silver = MakeMat("Metal", new Color(0.55f, 0.58f, 0.62f));

        // Create a separate additive scene. The existing Receipt_Please scene is preserved.
        Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        SceneManager.SetActiveScene(newScene);

        CreateCube("Masa", new Vector3(0, 0.9f, 0), new Vector3(6, 0.2f, 3.6f), wood);

        // Desk calendar
        CreateCube("Takvim tabanı", new Vector3(-1.25f, 1.08f, 0.65f),
            new Vector3(1.35f, 0.12f, 0.72f), dark);

        GameObject page = CreateCube("Takvim sayfası", new Vector3(-1.25f, 1.67f, 0.84f),
            new Vector3(1.15f, 1.0f, 0.07f), paper);
        page.transform.rotation = Quaternion.Euler(-8, 0, 0);

        CreateCube("Takvim üst başlığı", new Vector3(-1.25f, 2.02f, 0.79f),
            new Vector3(1.12f, 0.18f, 0.035f), blue);

        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                Material dayMat = (row == 0 && col == 0) ? red : silver;
                CreateCube("Takvim günü " + (row * 5 + col + 1),
                    new Vector3(-1.68f + col * 0.215f, 1.82f - row * 0.19f, 0.785f),
                    new Vector3(0.12f, 0.09f, 0.025f), dayMat);
            }
        }

        // Desk clock
        GameObject clockBody = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        clockBody.name = "Masa saati gövdesi";
        clockBody.transform.position = new Vector3(1.15f, 1.55f, 0.65f);
        clockBody.transform.rotation = Quaternion.Euler(90, 0, 0);
        clockBody.transform.localScale = new Vector3(0.88f, 0.13f, 0.88f);
        clockBody.GetComponent<Renderer>().sharedMaterial = dark;

        GameObject clockFace = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        clockFace.name = "Saat kadranı";
        clockFace.transform.position = new Vector3(1.15f, 1.55f, 0.50f);
        clockFace.transform.rotation = Quaternion.Euler(90, 0, 0);
        clockFace.transform.localScale = new Vector3(0.76f, 0.025f, 0.76f);
        clockFace.GetComponent<Renderer>().sharedMaterial = paper;

        for (int i = 0; i < 12; i++)
        {
            float angle = i * Mathf.PI / 6f;
            float x = 1.15f + Mathf.Sin(angle) * 0.30f;
            float y = 1.55f + Mathf.Cos(angle) * 0.30f;
            CreateCube("Saat işareti " + (i + 1), new Vector3(x, y, 0.465f),
                new Vector3(0.045f, 0.07f, 0.025f), dark);
        }

        CreateCube("Saat akrebi", new Vector3(1.08f, 1.62f, 0.455f),
            new Vector3(0.045f, 0.23f, 0.025f), blue);
        CreateCube("Saat yelkovanı", new Vector3(1.23f, 1.55f, 0.45f),
            new Vector3(0.27f, 0.04f, 0.025f), red);
        CreateSphere("Saat merkezi", new Vector3(1.15f, 1.55f, 0.43f),
            new Vector3(0.09f, 0.09f, 0.04f), gold);

        CreateCube("Zemin", new Vector3(0, -0.2f, 0), new Vector3(200, 0.15f, 200),
            MakeMat("Zemin Malzemesi", new Color(0.30f, 0.32f, 0.35f)));

        GameObject lightObject = new GameObject("Directional Light");
        Light sceneLight = lightObject.AddComponent<Light>();
        sceneLight.type = LightType.Directional;
        sceneLight.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(48, -30, 0);

        GameObject cameraObject = new GameObject("Main Camera");
        Camera sceneCamera = cameraObject.AddComponent<Camera>();
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(5.7f, 4.6f, -7.2f);
        cameraObject.transform.LookAt(new Vector3(0, 1.2f, 0.3f));
        sceneCamera.fieldOfView = 48;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        EditorSceneManager.SaveScene(newScene, "Assets/Scenes/TakvimVeSaat.unity");
        Debug.Log("Takvim ve saat için ayrı sahne oluşturuldu: Assets/Scenes/TakvimVeSaat.unity");
    }

    static Material MakeMat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.name = name;
        mat.color = color;
        return mat;
    }

    static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    static GameObject CreateSphere(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }
}
