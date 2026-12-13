using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Final_LotusMesh : MonoBehaviour
{
    [Range(5,16)] public int petals=9;
    [Range(.1f,.8f)] public float opening=.48f;
    [Range(6,24)] public int subdivisions=12;
    Mesh owned; bool dirty;
    void OnEnable(){Rebuild();}
    void OnValidate(){dirty=true;}
    void Update(){if(dirty){dirty=false;Rebuild();}}
    public Vector3 Petal(float u,float v,float angle,int layer)
    {
        float q=1-u;
        // Cubic Bezier profile, unlike the class bilinear patch.
        float reach=3*q*q*u*.12f+3*q*u*u*(opening+.12f)+u*u*u*(opening+.2f);
        float height=q*q*q*.06f+3*q*q*u*(-.02f)+3*q*u*u*.46f+u*u*u*(.34f+layer*.12f);
        float width=Mathf.Pow(Mathf.Sin(Mathf.PI*u),.75f)*.19f*(2*v-1);
        height+=.09f*Mathf.Pow(2*v-1,2)*Mathf.Sin(Mathf.PI*u);
        return new Vector3(Mathf.Cos(angle)*reach-Mathf.Sin(angle)*width,height,Mathf.Sin(angle)*reach+Mathf.Cos(angle)*width);
    }
    public void Rebuild()
    {
        var verts=new List<Vector3>();var uv=new List<Vector2>();var pink=new List<int>();var green=new List<int>();
        int n=Mathf.Clamp(subdivisions,6,24);
        for(int layer=0;layer<2;layer++) for(int p=0;p<petals;p++)
        {
            int first=verts.Count;float a=2*Mathf.PI*(p+layer*.5f)/petals;
            for(int i=0;i<=n;i++)for(int j=0;j<=6;j++)
            {float u=(float)i/n,v=j/6f;Vector3 pos=Petal(u,v,a,layer);if(layer==1){pos.x*=.72f;pos.z*=.72f;}verts.Add(pos);uv.Add(new Vector2(u,v));}
            Grid(pink,first,n,6);
        }
        Vector3[] centers={new Vector3(-.65f,-.04f,.1f),new Vector3(.75f,-.02f,.28f),new Vector3(.1f,-.01f,-.85f)};
        foreach(Vector3 center in centers)
        {
            int first=verts.Count;
            for(int r=0;r<=8;r++)for(int j=0;j<=48;j++)
            {
                float t=r/8f,a=.12f+(2*Mathf.PI-.24f)*j/48f;
                float rr=.63f*t*(1+.06f*Mathf.Sin(7*a));
                verts.Add(center+new Vector3(Mathf.Cos(a)*rr,.045f*t*t+.015f*Mathf.Sin(9*a)*t,Mathf.Sin(a)*rr));
                uv.Add(new Vector2(.5f+Mathf.Cos(a)*t*.5f,.5f+Mathf.Sin(a)*t*.5f));
            }
            Grid(green,first,8,48);
        }
        if(owned==null)owned=new Mesh{name="Final_BezierLotusAndLeaves",hideFlags=HideFlags.DontSave};
        owned.Clear();owned.SetVertices(verts);owned.SetUVs(0,uv);owned.subMeshCount=2;
        owned.SetTriangles(pink,0);owned.SetTriangles(green,1);owned.RecalculateNormals();owned.RecalculateTangents();owned.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh=owned;
    }
    static void Grid(List<int> t,int first,int nx,int ny)
    {for(int i=0;i<nx;i++)for(int j=0;j<ny;j++){int k=first+i*(ny+1)+j;t.AddRange(new[]{k,k+1,k+ny+2,k,k+ny+2,k+ny+1});}}
    void OnDestroy(){if(owned!=null){if(Application.isPlaying)Destroy(owned);else DestroyImmediate(owned);}}
}
