using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Worksheet8Builder
{
    public static void BuildProject()
    {
        CreateFolders();
        CreateMaterials();
        CreateAnimationsAndController();
        CreateScene();
        WriteReadme();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateFolders()
    {
        foreach (string path in new[] {"Assets/Animations", "Assets/Scripts", "Assets/Prefabs", "Assets/Scenes", "Assets/Materials", "Assets/Textures"})
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
                string name = System.IO.Path.GetFileName(path);
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = name;
        material.color = color;
        AssetDatabase.CreateAsset(material, $"Assets/Materials/{name}.mat");
        return material;
    }

    private static void CreateMaterials()
    {
        MakeMaterial("Ground_WarmGrey", new Color(0.42f, 0.42f, 0.38f));
        MakeMaterial("Looping_Blue", new Color(0.2f, 0.55f, 1f));
        MakeMaterial("OneShot_Orange", new Color(1f, 0.45f, 0.12f));
        MakeMaterial("StateMachine_Green", new Color(0.22f, 0.8f, 0.38f));
        MakeMaterial("Particle_White", Color.white);
    }

    private static AnimationClip CreateClip(string path, string name, bool loop)
    {
        AnimationClip clip = new AnimationClip { frameRate = 30f, name = name };
        if (loop)
        {
            SerializedObject serializedClip = new SerializedObject(clip);
            serializedClip.FindProperty("m_AnimationClipSettings.m_LoopTime").boolValue = true;
            serializedClip.ApplyModifiedProperties();
        }
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private static void CreateAnimationsAndController()
    {
        AnimationClip loop = CreateClip("Assets/Animations/LoopingMotion.anim", "LoopingMotion", true);
        AnimationCurve y = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 6f),
            new Keyframe(0.5f, 1.15f, 0f, 0f),
            new Keyframe(1f, 0f, -6f, 0f));
        AnimationCurve scale = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(0.5f, 1.35f),
            new Keyframe(1f, 1f));
        AnimationUtility.SetEditorCurve(loop, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.y"), y);
        AnimationUtility.SetEditorCurve(loop, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.x"), scale);
        AnimationUtility.SetEditorCurve(loop, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), scale);
        AnimationUtility.SetEditorCurve(loop, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.z"), scale);

        AnimationClip oneShot = CreateClip("Assets/Animations/OneShotRise.anim", "OneShotRise", false);
        AnimationUtility.SetEditorCurve(oneShot, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.y"),
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.35f, 1.8f), new Keyframe(0.8f, 1.8f)));
        AnimationUtility.SetEditorCurve(oneShot, EditorCurveBinding.FloatCurve("", typeof(Transform), "localEulerAnglesRaw.y"),
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.8f, 110f)));

        AnimationClip idle = CreateClip("Assets/Animations/ControllerIdle.anim", "ControllerIdle", true);
        AnimationUtility.SetEditorCurve(idle, EditorCurveBinding.FloatCurve("", typeof(Transform), "localEulerAnglesRaw.y"),
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 20f), new Keyframe(2f, 0f)));

        AnimationClip excited = CreateClip("Assets/Animations/ControllerExcited.anim", "ControllerExcited", true);
        AnimationUtility.SetEditorCurve(excited, EditorCurveBinding.FloatCurve("", typeof(Transform), "localEulerAnglesRaw.y"),
            new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 180f), new Keyframe(1f, 360f)));

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/PracticeAnimator.controller");
        controller.AddParameter("Excited", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Burst", AnimatorControllerParameterType.Trigger);
        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimatorState idleState = sm.AddState("Idle");
        idleState.motion = idle;
        AnimatorState excitedState = sm.AddState("Excited Loop");
        excitedState.motion = excited;
        AnimatorState oneShotState = sm.AddState("One Shot Burst");
        oneShotState.motion = oneShot;
        sm.defaultState = idleState;
        AnimatorStateTransition toExcited = idleState.AddTransition(excitedState);
        toExcited.hasExitTime = false;
        toExcited.AddCondition(AnimatorConditionMode.If, 0, "Excited");
        AnimatorStateTransition toIdle = excitedState.AddTransition(idleState);
        toIdle.hasExitTime = false;
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "Excited");
        AnimatorStateTransition trigger = idleState.AddTransition(oneShotState);
        trigger.hasExitTime = false;
        trigger.AddCondition(AnimatorConditionMode.If, 0, "Burst");
        AnimatorStateTransition back = oneShotState.AddTransition(idleState);
        back.hasExitTime = true;
        back.exitTime = 0.92f;
    }

    private static void CreateScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Material groundMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Ground_WarmGrey.mat");
        Material blueMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Looping_Blue.mat");
        Material orangeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/OneShot_Orange.mat");
        Material greenMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/StateMachine_Green.mat");

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground Plane";
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        GameObject looping = GameObject.CreatePrimitive(PrimitiveType.Cube);
        looping.name = "Object 1 - Looping Keyframe Animation";
        looping.transform.position = new Vector3(-3, 0.5f, 0);
        looping.GetComponent<Renderer>().sharedMaterial = blueMat;
        Animation animation = looping.AddComponent<Animation>();
        AnimationClip loopClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/LoopingMotion.anim");
        animation.AddClip(loopClip, loopClip.name);
        animation.clip = loopClip;
        animation.playAutomatically = true;

        GameObject oneShot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        oneShot.name = "Object 2 - One Shot Animation Clip";
        oneShot.transform.position = new Vector3(0, 0.8f, 0);
        oneShot.GetComponent<Renderer>().sharedMaterial = orangeMat;
        Animation oneShotAnimation = oneShot.AddComponent<Animation>();
        AnimationClip oneShotClip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/OneShotRise.anim");
        oneShotAnimation.AddClip(oneShotClip, oneShotClip.name);
        oneShotAnimation.clip = oneShotClip;
        oneShotAnimation.playAutomatically = false;

        GameObject stateMachine = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        stateMachine.name = "Object 3 - Animator State Machine";
        stateMachine.transform.position = new Vector3(3, 0.8f, 0);
        stateMachine.GetComponent<Renderer>().sharedMaterial = greenMat;
        Animator animator = stateMachine.AddComponent<Animator>();
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/PracticeAnimator.controller");

        GameObject driver = new GameObject("Input Driver - Space Bool, Return Trigger, B Burst");
        AnimatorInputDriver inputDriver = driver.AddComponent<AnimatorInputDriver>();
        inputDriver.targetAnimator = animator;

        CreateContinuousParticles();
        ParticleSystem burst = CreateBurstParticles();
        BurstParticleInput burstInput = driver.AddComponent<BurstParticleInput>();
        burstInput.burstParticles = burst;

        Light light = new GameObject("Directional Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        light.intensity = 1.15f;

        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 4.5f, -8f);
        camera.transform.rotation = Quaternion.Euler(30, 0, 0);

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/AnimVFX_Practice.unity", true) };
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/AnimVFX_Practice.unity");
    }

    private static void CreateContinuousParticles()
    {
        GameObject obj = new GameObject("FX_Embers_Continuous");
        obj.transform.position = new Vector3(0, 1.8f, 0);
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = 3f;
        main.startSpeed = 0.8f;
        main.startSize = 0.09f;
        main.maxParticles = 240;
        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(8, 1, 5);
        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 55f;
        ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.45f, 0.16f), 0f), new GradientColorKey(new Color(1f, 0.95f, 0.45f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.75f, 0.2f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        ParticleSystem.NoiseModule noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.45f;
        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Particle_White.mat");
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
    }

    private static ParticleSystem CreateBurstParticles()
    {
        GameObject obj = new GameObject("FX_Confetti_Burst_Triggered");
        obj.transform.position = new Vector3(0, 1.2f, 2.2f);
        ParticleSystem ps = obj.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = 1.2f;
        main.startSpeed = 3.5f;
        main.startSize = 0.16f;
        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0, 35) });
        ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.cyan, 0f), new GradientColorKey(Color.magenta, 0.5f), new GradientColorKey(Color.yellow, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 0.25f), new Keyframe(1, 1.4f)));
        return ps;
    }

    private static void WriteReadme()
    {
        System.IO.File.WriteAllText("README.md",
@"# SWE-402 Worksheet 8 - Animation + VFX Practice

Open Assets/Scenes/AnimVFX_Practice.unity.

Controls:
- Hold Space to drive the Animator bool transition from Idle to Excited Loop.
- Press Return to trigger the one-shot Animator state.
- Press B to play the burst particle system.

Checklist coverage:
- LoopingMotion.anim animates position and scale with three keyframes and eased curves.
- OneShotRise.anim is a non-looping one-shot clip on a different object.
- PracticeAnimator.controller has Idle, Excited Loop, and One Shot Burst states, with Bool and Trigger parameters and immediate conditioned transitions.
- FX_Embers_Continuous is a custom continuous particle system with Box shape, prewarm, color over lifetime, noise, and assigned material.
- FX_Confetti_Burst_Triggered is non-looping, Play On Awake off, burst-only emission, color fade, size over lifetime, and script-triggered playback.
");
    }
}
