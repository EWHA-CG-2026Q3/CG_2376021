using System.Collections.Generic;
using UnityEngine;

// Original sword-leaf / iris mesh. S22 Bezier profiles + S23 sampled surface grids.
[ExecuteAlways, RequireComponent(typeof(MeshFilter),typeof(MeshRenderer))]
public class Final_IrisClump : MonoBehaviour
{
    [Range(6,22)] public int leafCount=13;
    [Range(.4f,1.6f)] public float height=1;
    [Range(4,20)] public int segments=10;
    public int seed=19;
    public bool flowers=true;
    Mesh owned;bool dirty;
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<Color> colors=new List<Color>();
    readonly List<int> leafTriangles=new List<int>(),flowerTriangles=new List<int>();
    void OnEnable(){Rebuild();}
    void OnValidate(){dirty=true;}
    void Update(){if(dirty){dirty=false;Rebuild();}}
    float Random(System.Random r,float a,float b){return Mathf.Lerp(a,b,(float)r.NextDouble());}
    static Vector3 Bezier(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){float q=1-t;return q*q*q*a+3*q*q*t*b+3*q*t*t*c+t*t*t*d;}
    public void Rebuild()
    {
        vertices.Clear();uv.Clear();colors.Clear();leafTriangles.Clear();flowerTriangles.Clear();
        var rng=new System.Random(seed);int n=Mathf.Clamp(segments,4,20);
        for(int k=0;k<Mathf.Clamp(leafCount,6,22);k++)
        {
            float a=k*2.399963f+Random(rng,-.2f,.2f),h=height*Random(rng,.58f,1.08f),lean=Random(rng,.24f,.65f);
            Vector3 direction=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),side=new Vector3(-direction.z,0,direction.x);
            Vector3 origin=direction*Random(rng,.015f,.13f);
            float width=Random(rng,.035f,.067f);Color tint=Color.Lerp(new Color(.66f,.80f,.58f),Color.white,Random(rng,0,1));
            int first=vertices.Count;
            for(int i=0;i<=n;i++)for(int j=0;j<3;j++)
            {
                float t=i/(float)n,s=j-1;
                Vector3 center=Bezier(origin,origin+Vector3.up*h*.47f,origin+Vector3.up*h*.95f+direction*lean*.35f,origin+Vector3.up*h*.86f+direction*lean,t);
                float w=width*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*(.04f+.96f*t))),.72f);
                vertices.Add(center+side*(s*w)+Vector3.up*((1-Mathf.Abs(s))*.018f*Mathf.Sin(Mathf.PI*t)));
                uv.Add(new Vector2(j*.5f,t));colors.Add(tint);
            }
            Grid(leafTriangles,first,n,2);
        }
        if(flowers)for(int f=0;f<2;f++)
        {
            Vector3 center=new Vector3(f==0?-.08f:.16f,height*(f==0?.92f:1.08f),f==0?.07f:-.10f);
            // A narrow curved blade doubles as the flower stalk, using the leaf material.
            int first=vertices.Count;
            for(int i=0;i<=n;i++)for(int j=0;j<2;j++){float t=i/(float)n;vertices.Add(Vector3.Lerp(Vector3.zero,center,t)+new Vector3((j-.5f)*.018f,0,.03f*Mathf.Sin(t*Mathf.PI)));uv.Add(new Vector2(j,t));colors.Add(Color.white);}
            Grid(leafTriangles,first,n,1);
            for(int p=0;p<6;p++)
            {
                bool fall=p<3;float a=(p%3)*Mathf.PI*2/3+(fall?0:Mathf.PI/3);
                Vector3 dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),side=new Vector3(-dir.z,0,dir.x);
                first=vertices.Count;
                for(int i=0;i<=8;i++)for(int j=0;j<5;j++)
                {
                    float t=i/8f,s=j/2f-1;
                    Vector3 mid=fall?Bezier(center,center+dir*.13f+Vector3.up*.12f,center+dir*.29f+Vector3.up*.04f,center+dir*.27f-Vector3.up*.10f,t):Bezier(center,center+Vector3.up*.17f,center+Vector3.up*.26f+dir*.10f,center+Vector3.up*.23f+dir*.17f,t);
                    vertices.Add(mid+side*(Mathf.Sin(Mathf.PI*t)*s*(fall?.10f:.065f)));
                    uv.Add(new Vector2(j/4f,t));
                    bool stripe=fall&&j==2&&t>.15f&&t<.68f;
                    colors.Add(stripe?new Color(1,.72f,.16f):Color.Lerp(new Color(.25f,.12f,.52f),new Color(.62f,.44f,.88f),t));
                }
                Grid(flowerTriangles,first,8,4);
            }
        }
        if(owned==null)owned=new Mesh{name="Final_IrisSwordLeaves",hideFlags=HideFlags.DontSave};
        owned.Clear();owned.SetVertices(vertices);owned.SetUVs(0,uv);owned.SetColors(colors);owned.subMeshCount=2;
        owned.SetTriangles(leafTriangles,0);owned.SetTriangles(flowerTriangles,1);owned.RecalculateNormals();owned.RecalculateTangents();owned.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh=owned;
    }
    static void Grid(List<int> t,int first,int rows,int cols){for(int i=0;i<rows;i++)for(int j=0;j<cols;j++){int a=first+i*(cols+1)+j,b=a+cols+1;t.AddRange(new[]{a,b,a+1,a+1,b,b+1});}}
    void OnDestroy(){if(owned!=null){if(Application.isPlaying)Destroy(owned);else DestroyImmediate(owned);}}
}
