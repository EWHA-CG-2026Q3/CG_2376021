using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Final_LabelSetup
{
    [MenuItem("CG/Final/Use Hidden Labels with Toggle")]
    public static void Install()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.path!="Assets/Final/Scenes/Final_StarlitPavilion.unity")throw new System.InvalidOperationException("Open the Final scene outside Play mode.");
        foreach(var old in Object.FindObjectsByType<FinalLabel>(FindObjectsSortMode.None))
        {
            var source=new SerializedObject(old);var next=old.gameObject.AddComponent<Final_ObjectLabel>();var target=new SerializedObject(next);
            target.FindProperty("label").stringValue=source.FindProperty("label").stringValue;target.FindProperty("offset").vector3Value=source.FindProperty("offset").vector3Value;target.ApplyModifiedPropertiesWithoutUndo();
            Object.DestroyImmediate(old);
        }
        if(Object.FindFirstObjectByType<Final_LabelToggle>()==null){var go=new GameObject("Final_LabelControls",typeof(Final_LabelToggle));go.transform.SetParent(GameObject.Find("Final_Additions").transform,false);}
        Final_LabelToggle.SetVisible(false);SceneView.RepaintAll();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
    }
}

[InitializeOnLoad]
public static class Final_LabelSceneButton
{
    static Final_LabelSceneButton(){SceneView.duringSceneGui+=Draw;}
    static void Draw(SceneView view)
    {
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!="Assets/Final/Scenes/Final_StarlitPavilion.unity")return;
        Handles.BeginGUI();
        if(GUI.Button(new Rect(view.position.width-184,8,166,27),Final_LabelToggle.Visible?"설명 숨기기 (L)":"설명 표시 (L)")){Final_LabelToggle.Toggle();SceneView.RepaintAll();}
        Handles.EndGUI();
    }
}
