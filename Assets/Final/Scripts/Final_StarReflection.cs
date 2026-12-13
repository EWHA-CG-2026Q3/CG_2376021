using System.Collections.Generic;
using UnityEngine;

// Reads the actual sky mesh: reflected stars reuse precisely the sky phases/intensities.
[ExecuteAlways]
public class Final_StarReflection : MonoBehaviour
{
    public Mid_StarField sky;
    readonly Vector4[] directions=new Vector4[24];
    readonly Vector4[] data=new Vector4[24];
    readonly List<Vector4> source=new List<Vector4>();
    MaterialPropertyBlock block;
    bool bound;
    void OnEnable(){bound=false;}
    void Update()
    {
        if(sky==null)return;
        var mesh=sky.GetComponent<MeshFilter>().sharedMesh;
        if(mesh==null)return;
        if(!bound)
        {
            mesh.GetUVs(1,source);var verts=mesh.vertices;var chosen=new List<int>();
            for(int i=0;i<source.Count;i+=4)if(verts[i].y>40)chosen.Add(i);
            chosen.Sort((a,b)=>source[b].y.CompareTo(source[a].y));
            for(int k=0;k<24&&k<chosen.Count;k++)
            {int i=chosen[k];Vector3 center=(verts[i]+verts[i+1]+verts[i+2]+verts[i+3])*.25f;directions[k]=sky.transform.TransformDirection(center.normalized);data[k]=source[i];}
            bound=true;
        }
        if(block==null)block=new MaterialPropertyBlock();
        var renderer=GetComponent<Renderer>();renderer.GetPropertyBlock(block,0);
        block.SetVectorArray("_Stars",directions);block.SetVectorArray("_StarData",data);
        var mat=sky.GetComponent<Renderer>().sharedMaterial;
        block.SetFloat("_TwinkleSpeed",mat.GetFloat("_TwinkleSpeed"));
        block.SetFloat("_TwinkleAmount",mat.GetFloat("_TwinkleAmount"));
        renderer.SetPropertyBlock(block,0);
    }
}
