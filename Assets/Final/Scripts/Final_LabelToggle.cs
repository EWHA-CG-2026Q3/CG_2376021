using UnityEngine;
using UnityEngine.InputSystem;

// One scene-level switch owns the labels; labels start hidden on every Play entry.
public class Final_LabelToggle : MonoBehaviour
{
    public static bool Visible {get;private set;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetVisibility(){Visible=false;}
    public static void SetVisible(bool value){Visible=value;}
    public static void Toggle(){Visible=!Visible;}
    void Update(){if(Keyboard.current!=null&&Keyboard.current.lKey.wasPressedThisFrame)Toggle();}
    void OnGUI()
    {
        var style=new GUIStyle(GUI.skin.button){fontSize=15};
        if(GUI.Button(new Rect(Screen.width-176,16,160,36),Visible?"설명 숨기기 (L)":"설명 표시 (L)",style))Toggle();
    }
}
