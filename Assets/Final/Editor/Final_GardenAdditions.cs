using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// A one-shot, explicitly requested scene extension; never rebuilds or replaces Mid.
public static class Final_GardenAdditions
{
    const string ScenePath="Assets/Final/Scenes/Final_StarlitPavilion.unity";
    [MenuItem("CG/Final/Add Iris and Koi")]
    public static void Install()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before installing.");
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=ScenePath)throw new InvalidOperationException("Open the existing Final scene first.");
        if(GameObject.Find("Final_LivingPond")!=null)throw new InvalidOperationException("Iris and koi already installed; no objects were duplicated.");
        var pond=GameObject.Find("Mid_Pond").transform;
        var root=new GameObject("Final_LivingPond");Undo.RegisterCreatedObjectUndo(root,"Add iris and koi");
        root.transform.SetParent(GameObject.Find("Final_Additions").transform,false);
        var leaf=Material("Final_Iris_Leaf","CG/Final/IrisLeaf");
        leaf.SetColor("_BaseColor",new Color(.19f,.41f,.16f));leaf.SetColor("_TipColor",new Color(.42f,.61f,.23f));
        leaf.SetColor("_RimColor",new Color(.14f,.26f,.30f));leaf.SetFloat("_RimPower",4);
        var fish=Material("Final_Koi_VertexColor","CG/Final/KoiVertexColor");
        var flower=Material("Final_Iris_Petal","CG/Final/KoiVertexColor");flower.SetFloat("_Shininess",18);
        // Asymmetric groups leave the front lamps, bench, stepping stones and star dial unobstructed.
        float[] angles={123,179,218,53,86};
        for(int group=0;group<angles.Length;group++)
        {
            float a=angles[group]*Mathf.Deg2Rad;
            float radius=3.2f*(1+.14f*Mathf.Sin(3*a+.7f)+.08f*Mathf.Sin(5*a+2.1f)+.04f*Mathf.Sin(9*a));
            var patch=new GameObject("Iris_Group_"+(group+1)).transform;patch.SetParent(root.transform,false);
            patch.position=pond.TransformPoint(new Vector3(Mathf.Cos(a)*(radius+.22f),.015f,Mathf.Sin(a)*(radius+.22f)));
            for(int j=0;j<3;j++)
            {
                var go=new GameObject("Iris_"+(group+1)+"_"+(j+1),typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(patch,false);
                go.transform.localPosition=new Vector3((j-1)*.27f,0,(j==1?.12f:-.12f));go.transform.localRotation=Quaternion.Euler(0,group*47+j*73,0);
                go.GetComponent<MeshRenderer>().sharedMaterials=new[]{leaf,flower};
                var iris=go.AddComponent<Final_IrisClump>();iris.height=.66f+(group%3)*.13f+(j==1?.23f:0);iris.seed=31+group*9+j;iris.leafCount=10+j*2;iris.flowers=j==1;iris.Rebuild();
            }
        }
        for(int i=0;i<3;i++)
        {
            var go=new GameObject("Final_Koi_"+(i+1),typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(root.transform,false);
            var koi=go.AddComponent<Final_Koi>();koi.pond=pond;koi.fishMaterial=fish;koi.pattern=i;koi.phase=.12f+i*.29f;koi.period=29+i*5;
            koi.routeRadii=new Vector2(2.05f-i*.22f,1.80f-i*.08f);koi.routeOffset=new Vector2(i==2?.15f:-.10f,-.12f);
            koi.waterLevel=-.018f;go.transform.localScale=Vector3.one*(i==1?.90f:1.05f);koi.Rebuild();koi.Sample(koi.phase);
        }
        EditorUtility.SetDirty(leaf);EditorUtility.SetDirty(fish);EditorUtility.SetDirty(flower);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("Assets/Final/Evidence");
        File.WriteAllText("Assets/Final/Evidence/Iris_Koi_techniques.txt",
            "Original additions: 5 groups / 15 iris clumps, 3 koi. No external assets.\n"+
            "Iris mesh: S03/04 loop triangles, S22 Bezier leaf profiles, S23 sampled surface grids.\n"+
            "Dedicated leaf shader: S19 Phong, S20 Rim, vertex color and UV-based midrib / root-to-tip tint. No vertex-shader animation.\n"+
            "Koi: original tapered ring mesh, colored patches stored in vertex colors (S20).\n"+
            "Koi movement: 4 connected cubic Bezier sections evaluated with S22 De Casteljau; separate child-tail rotation (S10).\n"+
            "Koi swim at the surface: the existing pond uses opaque water. No claim of underwater transparency or refraction.\n");
        Debug.Log("[Final] Added 15 iris clumps and 3 Bezier-swimming koi to the existing Final scene.");
    }
    static Material Material(string name,string shaderName)
    {
        string path="Assets/Final/Materials/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material!=null)return material;var shader=Shader.Find(shaderName);if(shader==null)throw new Exception("Missing shader "+shaderName);
        material=new Material(shader){name=name};AssetDatabase.CreateAsset(material,path);return material;
    }
    public static void MotionCheck()
    {
        foreach(var koi in Object.FindObjectsByType<Final_Koi>(FindObjectsSortMode.None))
        {
            var initial=koi.transform.position;koi.Sample(koi.phase+.05f);
            if(Vector3.Distance(initial,koi.transform.position)<.1f)throw new Exception("Koi did not move.");
            for(int j=0;j<=200;j++){var p=koi.Route(j/200f);if(!float.IsFinite(p.x)||!float.IsFinite(p.z))throw new Exception("Invalid Bezier sample.");}
            if(Vector3.Distance(koi.Route(0),koi.Route(1))>.001f)throw new Exception("Route does not close.");
            koi.Sample(koi.phase);
        }
    }
}
