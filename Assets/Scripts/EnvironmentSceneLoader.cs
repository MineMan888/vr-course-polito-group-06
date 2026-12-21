using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Put this on one object of the feedback/audio scene (A4-Feedback).
///
/// Edit mode: the Inspector shows a button to open the environment scene next to this one.
/// Play mode: if you press Play with this scene alone, the environment scene (A2-Environment)
///            is loaded additively. Its own LightingSceneLoader then loads A2-Lighting
///            and sets it as the active scene.
///
/// Builds: all scenes (A4-Feedback, A2-Environment, A2-Lighting) must be in
///         File > Build Profiles > Scene List.
/// </summary>
[DisallowMultipleComponent]
public class EnvironmentSceneLoader : MonoBehaviour
{
    [Tooltip("Exact name of the environment scene file, without the .unity extension.")]
    [SerializeField] string environmentSceneName = "A2-Environment";

    [Tooltip("When pressing Play, load the environment scene if it is not already loaded.")]
    [SerializeField] bool loadOnPlay = true;

    // ---------------------------------------------------------------- Play mode / player

    void Start()
    {
        if (!loadOnPlay)
            return;

        if (string.IsNullOrWhiteSpace(environmentSceneName))
        {
            Debug.LogError("[EnvironmentSceneLoader] Environment scene name is empty.");
            return;
        }

        if (SceneManager.GetSceneByName(environmentSceneName).isLoaded)
            return;

        AsyncOperation load = LoadEnvironmentSceneAdditively();
        if (load == null)
        {
            Debug.LogError($"[EnvironmentSceneLoader] Cannot load '{environmentSceneName}': is it in the project and Build Settings?");
            return;
        }

        // Only move the active scene away from this loader scene if nothing else (e.g. A2-Lighting)
        // has already taken over as the active scene.
        Scene loaderScene = gameObject.scene;
        load.completed += _ =>
        {
            Scene loaded = SceneManager.GetSceneByName(environmentSceneName);
            if (loaded.IsValid() && loaded.isLoaded && SceneManager.GetActiveScene() == loaderScene)
                SceneManager.SetActiveScene(loaded);
        };
    }

    AsyncOperation LoadEnvironmentSceneAdditively()
    {
#if UNITY_EDITOR
        // In the Editor the scene does not need to be in the Build Settings to try it out.
        string path = FindScenePath(environmentSceneName);
        return path == null
            ? null
            : EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
#else
        return Application.CanStreamedLevelBeLoaded(environmentSceneName)
            ? SceneManager.LoadSceneAsync(environmentSceneName, LoadSceneMode.Additive)
            : null;
#endif
    }

    // ---------------------------------------------------------------- Edit mode (Editor only)

#if UNITY_EDITOR
    public bool IsEnvironmentSceneLoaded =>
        !string.IsNullOrWhiteSpace(environmentSceneName) &&
        SceneManager.GetSceneByName(environmentSceneName).isLoaded;

    public bool IsInBuildSettings()
    {
        if (string.IsNullOrWhiteSpace(environmentSceneName))
            return false;

        foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            if (s.enabled && System.IO.Path.GetFileNameWithoutExtension(s.path) == environmentSceneName)
                return true;
        return false;
    }

    public void LoadEnvironmentSceneInEditor()
    {
        if (string.IsNullOrWhiteSpace(environmentSceneName))
        {
            Debug.LogError("[EnvironmentSceneLoader] Environment scene name is empty.");
            return;
        }

        if (SceneManager.GetSceneByName(environmentSceneName).isLoaded)
            return;

        string path = FindScenePath(environmentSceneName);
        if (path == null)
        {
            Debug.LogError($"[EnvironmentSceneLoader] No scene named '{environmentSceneName}' in the project.");
            return;
        }

        EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
    }

    static string FindScenePath(string sceneName)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Scene " + sceneName))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == sceneName)
                return path;
        }
        return null;
    }

    [CustomEditor(typeof(EnvironmentSceneLoader))]
    class EnvironmentSceneLoaderEditor : Editor
    {
        // Keep status synchronized with scene changes made anywhere in the Editor.
        public override bool RequiresConstantRepaint() => true;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var loader = (EnvironmentSceneLoader)target;

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(Application.isPlaying || loader.IsEnvironmentSceneLoaded))
            {
                if (GUILayout.Button("Load environment scene"))
                    loader.LoadEnvironmentSceneInEditor();
            }

            EditorGUILayout.Space();
            if (Application.isPlaying)
                EditorGUILayout.HelpBox("Play mode: the environment scene is loaded additively if needed.", MessageType.None);
            else if (!loader.IsEnvironmentSceneLoaded)
                EditorGUILayout.HelpBox("Environment scene NOT loaded. Press Play to load it automatically, or click the button above.", MessageType.Info);
            else
                EditorGUILayout.HelpBox("Environment scene is already loaded.", MessageType.Info);

            if (!Application.isPlaying && !loader.IsInBuildSettings())
                EditorGUILayout.HelpBox("The environment scene is not in the Build Settings. Add it before making a build.", MessageType.Warning);
        }
    }
#endif
}
