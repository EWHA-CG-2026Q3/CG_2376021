using UnityEngine;
using UnityEngine.InputSystem;

// Original scene-specific Catmull-Rom tour. Arc-length lookup avoids speed spikes.
public class Final_CameraTour : MonoBehaviour
{
    public Transform[] waypoints;
    public Vector3[] lookTargets;
    public float duration=105;
    public bool autoPlay=true;
    public bool running=true;
    public float elapsed;
    public SceneWalker walker;
    public Camera walkingCamera;
    public bool showControls=true;
    bool walking;
    bool resumeTour;
    float[] distances;
    const int Samples=1200;
    void Start() { BuildLengths(); running=autoPlay; }
    void Update()
    {
        var kb=Keyboard.current;
        if(kb!=null)
        {
            if(kb.cKey.wasPressedThisFrame&&walker!=null&&walkingCamera!=null)
            {
                walking=!walking;
                if(walking){resumeTour=running;running=false;}else{running=resumeTour;Cursor.lockState=CursorLockMode.None;}
                walker.enabled=walking;walkingCamera.enabled=walking;GetComponent<Camera>().enabled=!walking;
                var ownAudio=GetComponent<AudioListener>();if(ownAudio!=null)ownAudio.enabled=!walking;
                var walkAudio=walkingCamera.GetComponent<AudioListener>();if(walkAudio!=null)walkAudio.enabled=walking;
            }
            if(!walking&&kb.spaceKey.wasPressedThisFrame)running=!running;
            if(!walking&&kb.rKey.wasPressedThisFrame){elapsed=0;running=true;}
        }
        if(running) {elapsed=Mathf.Min(elapsed+Time.deltaTime,duration); Sample(elapsed/duration);if(elapsed>=duration) running=false;}
    }
    void OnGUI()
    {
        if(!showControls)return;
        GUI.Label(new Rect(18,Screen.height-32,850,28),walking?"C: camera tour   |   WASD: walk   |   click: look   |   Esc: release mouse   |   L: labels":"Space: pause / resume   |   R: restart tour   |   C: walk   |   L: labels");
    }
    public void BuildLengths()
    {
        distances=new float[Samples+1];Vector3 prev=Point(0);
        for(int i=1;i<=Samples;i++) {Vector3 p=Point((float)i/Samples);distances[i]=distances[i-1]+Vector3.Distance(prev,p);prev=p;}
    }
    public void Sample(float progress)
    {
        if(waypoints==null||waypoints.Length<2) return;
        if(distances==null) BuildLengths();
        float target=Mathf.Clamp01(progress)*distances[Samples];
        int index=System.Array.BinarySearch(distances,target);if(index<0)index=~index;
        index=Mathf.Clamp(index,1,Samples);
        float t=(index-1+Mathf.InverseLerp(distances[index-1],distances[index],target))/Samples;
        transform.position=Point(t);
        float f=t*(waypoints.Length-1);int s=Mathf.Min(Mathf.FloorToInt(f),waypoints.Length-2);
        if(lookTargets!=null&&lookTargets.Length==waypoints.Length)
        {Vector3 aim=Vector3.Lerp(lookTargets[s],lookTargets[s+1],Mathf.SmoothStep(0,1,f-s));transform.rotation=Quaternion.LookRotation(aim-transform.position);}
    }
    Vector3 Point(float t)
    {
        if(waypoints==null||waypoints.Length<2)return transform.position;
        float f=Mathf.Clamp01(t)*(waypoints.Length-1);int i=Mathf.Min(Mathf.FloorToInt(f),waypoints.Length-2);float u=f-i;
        Vector3 a=waypoints[Mathf.Max(0,i-1)].position,b=waypoints[i].position,c=waypoints[i+1].position,d=waypoints[Mathf.Min(waypoints.Length-1,i+2)].position;
        return .5f*((2*b)+(-a+c)*u+(2*a-5*b+4*c-d)*u*u+(-a+3*b-3*c+d)*u*u*u);
    }
    void OnDrawGizmosSelected()
    {
        if(waypoints==null||waypoints.Length<2)return;
        Gizmos.color=new Color(.3f,.85f,1);Vector3 p=Point(0);
        for(int i=1;i<=240;i++){Vector3 q=Point(i/240f);Gizmos.DrawLine(p,q);p=q;}
        foreach(var w in waypoints)if(w!=null)Gizmos.DrawWireSphere(w.position,.15f);
    }
}
