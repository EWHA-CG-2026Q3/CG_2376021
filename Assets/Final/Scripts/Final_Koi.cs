using System.Collections.Generic;
using UnityEngine;

// S03/04 loop mesh + S20 vertex colors; S22 Bezier movement; S10 child-tail rotation.
[ExecuteAlways, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Final_Koi : MonoBehaviour
{
    public Transform pond;
    public Transform tail,leftFin,rightFin;
    public Material fishMaterial;
    [Range(0,2)] public int pattern;
    public float period=29,phase;
    public Vector2 routeRadii=new Vector2(2.1f,1.85f);
    public Vector2 routeOffset;
    public float waterLevel=-.018f;
    Mesh bodyMesh,tailMesh,finMesh;bool dirty;
    void OnEnable(){Rebuild();Sample(phase);}
    void OnValidate(){dirty=true;}
    void Update(){if(dirty){dirty=false;Rebuild();}if(Application.isPlaying)Sample(Time.time/Mathf.Max(8,period)+phase);}
    public void Rebuild()
    {
        bodyMesh=Keep(bodyMesh,"Final_KoiBody");tailMesh=Keep(tailMesh,"Final_KoiForkedTail");finMesh=Keep(finMesh,"Final_KoiPairedFins");
        var v=new List<Vector3>();var t=new List<int>();var c=new List<Color>();
        const int rings=14,sides=16;
        for(int i=0;i<=rings;i++)for(int j=0;j<=sides;j++)
        {
            float u=i/(float)rings,a=j/(float)sides*Mathf.PI*2;
            float profile=Mathf.Pow(Mathf.Sin(Mathf.PI*(.025f+.95f*u)),.72f);
            float z=Mathf.Lerp(-.43f,.48f,u),width=.14f*profile*(.78f+.22f*u);
            v.Add(new Vector3(Mathf.Cos(a)*width,.045f+Mathf.Sin(a)*.055f*profile,z));
            bool patch=(u>.2f&&u<.43f&&Mathf.Sin(a+.6f+pattern*.4f)>-.15f)||(u>.58f&&u<.78f&&Mathf.Sin(a-pattern*.4f)>.2f);
            Color baseColor=pattern==1?new Color(.83f,.46f,.095f):new Color(.80f,.76f,.63f);
            Color mark=new Color(.78f,.16f,.035f);
            if(pattern==2&&u>.60f&&u<.73f)mark=new Color(.055f,.07f,.075f);
            c.Add(Color.Lerp(new Color(.45f,.49f,.43f),patch?mark:baseColor,Mathf.Clamp01(.5f+.6f*Mathf.Sin(a))));
        }
        Grid(t,rings,sides);
        // Close the snout and tail end of the ring mesh.
        for(int end=0;end<2;end++)
        {
            int cap=v.Count,ring=end==0?0:rings*(sides+1);
            v.Add(new Vector3(0,.045f,end==0?-.43f:.48f));c.Add(new Color(.72f,.66f,.50f));
            for(int j=0;j<sides;j++)if(end==0)t.AddRange(new[]{cap,ring+j+1,ring+j});else t.AddRange(new[]{cap,ring+j,ring+j+1});
        }
        // Raised dorsal fin and tiny black eyes are custom triangles, not primitive objects.
        Tri(v,t,c,new Vector3(0,.09f,-.20f),new Vector3(0,.125f,-.08f),new Vector3(0,.09f,.19f),new Color(.72f,.40f,.12f));
        for(int sign=-1;sign<=1;sign+=2)
        {
            Vector3 eye=new Vector3(sign*.074f,.076f,.363f);
            int k=v.Count;v.Add(eye);c.Add(new Color(.018f,.025f,.026f));
            for(int j=0;j<=10;j++){float a=j*Mathf.PI*2/10;v.Add(eye+new Vector3(Mathf.Cos(a)*.018f,.006f,Mathf.Sin(a)*.018f));c.Add(new Color(.018f,.025f,.026f));}
            for(int j=0;j<10;j++)t.AddRange(new[]{k,k+2+j,k+1+j});
        }
        Apply(bodyMesh,v,t,c);GetComponent<MeshFilter>().sharedMesh=bodyMesh;
        var finColor=pattern==1?new Color(.84f,.58f,.25f):new Color(.82f,.59f,.42f);
        v=new List<Vector3>{new Vector3(-.025f,.060f,0),new Vector3(.025f,.060f,0),new Vector3(-.16f,.067f,-.31f),new Vector3(0,.062f,-.22f),new Vector3(.16f,.067f,-.31f)};
        Apply(tailMesh,v,new List<int>{0,2,3,0,3,1,1,3,4},Solid(5,finColor));
        v=new List<Vector3>{Vector3.zero,new Vector3(.14f,.006f,-.07f),new Vector3(.18f,.008f,-.13f),new Vector3(.14f,.008f,-.19f),new Vector3(.06f,.003f,-.17f),new Vector3(0,0,-.10f)};
        Apply(finMesh,v,new List<int>{0,1,2,0,2,3,0,3,4,0,4,5},Solid(6,finColor));
        tail=Child("TailPivot",tail,tailMesh,new Vector3(0,0,-.43f));
        leftFin=Child("LeftFinPivot",leftFin,finMesh,new Vector3(-.09f,.060f,.15f));leftFin.localScale=new Vector3(-1,1,1);
        rightFin=Child("RightFinPivot",rightFin,finMesh,new Vector3(.09f,.060f,.15f));
        GetComponent<MeshRenderer>().sharedMaterial=fishMaterial;
    }
    Transform Child(string name,Transform existing,Mesh mesh,Vector3 position)
    {
        if(existing==null){existing=transform.Find(name);if(existing==null){existing=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)).transform;existing.SetParent(transform,false);}}
        existing.localPosition=position;existing.GetComponent<MeshFilter>().sharedMesh=mesh;existing.GetComponent<MeshRenderer>().sharedMaterial=fishMaterial;return existing;
    }
    public Vector3 Route(float p)
    {
        // Four cubic Bezier sections close the loop; the usual circle approximation is scaled into an ellipse.
        p=Mathf.Repeat(p,1)*4;int section=Mathf.FloorToInt(p);float t=p-section,a=section*Mathf.PI*.5f,b=a+Mathf.PI*.5f,k=.55228475f;
        Vector2 start=new Vector2(Mathf.Cos(a),Mathf.Sin(a)),end=new Vector2(Mathf.Cos(b),Mathf.Sin(b));
        Vector2 h1=start+new Vector2(-start.y,start.x)*k,h2=end-new Vector2(-end.y,end.x)*k;
        // De Casteljau, the same repeated linear interpolation as S22.
        Vector2 a1=Vector2.Lerp(start,h1,t),b1=Vector2.Lerp(h1,h2,t),c1=Vector2.Lerp(h2,end,t);
        Vector2 q=Vector2.Lerp(Vector2.Lerp(a1,b1,t),Vector2.Lerp(b1,c1,t),t);
        return new Vector3(routeOffset.x+q.x*routeRadii.x,waterLevel,routeOffset.y+q.y*routeRadii.y);
    }
    public void Sample(float p)
    {
        if(pond==null)return;
        Vector3 local=Route(p),next=Route(p+.001f);
        transform.position=pond.TransformPoint(local);transform.rotation=Quaternion.LookRotation(pond.TransformDirection(next-local),Vector3.up);
        float beat=p*Mathf.PI*2*period*1.25f;
        if(tail!=null)tail.localRotation=Quaternion.Euler(0,Mathf.Sin(beat)*22,0);
        if(leftFin!=null)leftFin.localRotation=Quaternion.Euler(0,Mathf.Sin(beat+.8f)*10,0);
        if(rightFin!=null)rightFin.localRotation=Quaternion.Euler(0,-Mathf.Sin(beat+.8f)*10,0);
    }
    static Mesh Keep(Mesh m,string name){return m!=null?m:new Mesh{name=name,hideFlags=HideFlags.DontSave};}
    static List<Color> Solid(int n,Color color){var l=new List<Color>();for(int i=0;i<n;i++)l.Add(color);return l;}
    static void Tri(List<Vector3> v,List<int> t,List<Color> c,Vector3 a,Vector3 b,Vector3 d,Color color){int i=v.Count;v.AddRange(new[]{a,b,d});c.AddRange(new[]{color,color,color});t.AddRange(new[]{i,i+1,i+2});}
    static void Grid(List<int> t,int rows,int cols){for(int i=0;i<rows;i++)for(int j=0;j<cols;j++){int a=i*(cols+1)+j,b=a+cols+1;t.AddRange(new[]{a,a+1,b,a+1,b+1,b});}}
    static void Apply(Mesh m,List<Vector3> v,List<int> t,List<Color> c){m.Clear();m.SetVertices(v);m.SetTriangles(t,0);m.SetColors(c);m.RecalculateNormals();m.RecalculateBounds();}
    void OnDestroy(){foreach(var m in new[]{bodyMesh,tailMesh,finMesh})if(m!=null){if(Application.isPlaying)Destroy(m);else DestroyImmediate(m);}}
}
