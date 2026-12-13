using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Final-scene adaptation of S30 FinalLabel; its original course file is preserved.
public class Final_ObjectLabel : MonoBehaviour
{
    [SerializeField] string label="";
    [SerializeField] Vector3 offset=Vector3.up;
    void OnGUI()
    {
        if(!Final_LabelToggle.Visible)return;
        var camera=Camera.main;if(camera==null)return;
        Vector3 p=camera.WorldToScreenPoint(transform.position+offset);if(p.z<=0)return;
        var style=Style(GUI.skin.label);Vector2 size=style.CalcSize(new GUIContent(label));
        GUI.Label(new Rect(p.x-size.x*.5f,Screen.height-p.y-size.y*.5f,size.x,size.y),label,style);
    }
#if UNITY_EDITOR
    void OnDrawGizmos(){if(Final_LabelToggle.Visible)Handles.Label(transform.position+offset,label,Style(EditorStyles.boldLabel));}
#endif
    static GUIStyle Style(GUIStyle source){var style=new GUIStyle(source){fontSize=18,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};style.normal.textColor=Color.yellow;return style;}
}
