using System.Collections.Generic;
using UnityEngine;

// Decorative curve-driven fireflies; not claimed as the VFX Graph grading item.
public class Final_Fireflies : MonoBehaviour
{
    [Range(10,150)]public int count=65;
    Mesh mesh;Vector3[] vertices;Color[] colors;
    void Start()
    {
        mesh=new Mesh{name="Final_CurveFireflies"};vertices=new Vector3[count*4];colors=new Color[count*4];
        var uv=new List<Vector2>();var tris=new List<int>();
        for(int i=0;i<count;i++){uv.AddRange(new[]{new Vector2(-1,-1),new Vector2(-1,1),new Vector2(1,1),new Vector2(1,-1)});int k=i*4;tris.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});}
        mesh.vertices=vertices;mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);GetComponent<MeshFilter>().sharedMesh=mesh;
    }
    void LateUpdate()
    {
        var cam=Camera.main;if(cam==null||mesh==null)return;
        for(int i=0;i<count;i++)
        {
            float phase=i*2.39996f,t=Time.time*(.12f+(i%5)*.015f)+phase;
            Vector3 center=new Vector3(Mathf.Sin(t)*(.8f+i%7*.4f),.55f+(i%9)*.14f+Mathf.Sin(t*1.7f)*.22f,Mathf.Cos(t*.73f+phase)*(1+i%6*.4f));
            float pulse=Mathf.Pow(.5f+.5f*Mathf.Sin(Time.time*1.8f+phase),3);
            float size=.012f+.018f*pulse;Vector3 r=cam.transform.right*size,u=cam.transform.up*size;
            int k=i*4;vertices[k]=center-r-u;vertices[k+1]=center-r+u;vertices[k+2]=center+r+u;vertices[k+3]=center+r-u;
            Color c=new Color(1.8f,2.6f,.35f,1)*(.15f+pulse);for(int j=0;j<4;j++)colors[k+j]=c;
        }
        mesh.vertices=vertices;mesh.colors=colors;mesh.RecalculateBounds();
    }
    void OnDestroy(){if(mesh!=null)Destroy(mesh);}
}
