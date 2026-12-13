using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;
using Object=UnityEngine.Object;

public static class Final_SceneBuilder
{
    const string Root="Assets/Final/";
    public const string ScenePath=Root+"Scenes/Final_StarlitPavilion.unity";
    static Transform additions;
    [MenuItem("CG/Final/Build Starlit Pavilion")]
    public static void Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode first.");
        if(File.Exists(ScenePath))throw new InvalidOperationException("Final scene already exists. Open it to edit; builder does not overwrite it.");
        foreach(string p in new[]{"Scenes","Materials","Textures","Profiles","Evidence","Meshes"})Directory.CreateDirectory(Root+p);
        var scene=EditorSceneManager.OpenScene("Assets/Mid/Scenes/Mid_Landscape.unity",OpenSceneMode.Single);
        EditorSceneManager.SaveScene(scene,ScenePath);
        foreach(var root in scene.GetRootGameObjects())
            if(new[]{"Cube","Sphere","Capsule","Plane","S12_Diamond","S12_Pyramid","S12_Tetrahedron"}.Contains(root.name))Object.DestroyImmediate(root);
        additions=new GameObject("Final_Additions").transform;
        Textures();
        var bronze=Material("Final_StarDial_Bronze","CG/Final/MoonBronze");
        bronze.SetColor("_BaseColor",new Color(.85f,.73f,.54f));bronze.SetColor("_RimColor",new Color(.08f,.16f,.22f));
        bronze.SetTexture("_BaseMap",Texture("Stone_BaseColor"));bronze.SetTexture("_BumpMap",Texture("Stone_Normal"));bronze.SetTexture("_OcclusionMap",Texture("Stone_AO"));
        var wood=Material("Final_MoonBench_Wood","CG/Final/WarmWood");wood.SetTexture("_BaseMap",Texture("Wood_BaseColor"));wood.SetColor("_BaseColor",new Color(.75f,.66f,.5f));
        GameObject dial=Node("Final_StarDial",new Vector3(-3.7f,.02f,-7.6f));
        var top=Lit("Final_StarDial_Top",new Color(.55f,.43f,.24f),.35f,.45f,Color.black);
        dial.AddComponent<MeshFilter>();dial.AddComponent<MeshRenderer>().sharedMaterials=new[]{bronze,top};dial.AddComponent<Final_StarDialMesh>();
        Label(dial,"[기말] 코드 메시: 팔각 별빛 받침",new Vector3(0,1.0f,0));
        Label(dial,"[기말] ⑤ 조명 1: 청동 정반사와 달빛 림",new Vector3(0,1.3f,0));
        BuildBench(wood);
        var pink=Lit("Final_Lotus_Petals",new Color(.82f,.32f,.4f),.0f,.4f,new Color(.2f,.035f,.05f));pink.SetFloat("_Cull",0);
        var green=Lit("Final_Lotus_Leaves",new Color(.09f,.32f,.17f),.0f,.55f,Color.black);green.SetFloat("_Cull",0);
        Vector3 pond=GameObject.Find("Mid_Pond").transform.position;
        for(int i=0;i<3;i++)
        {
            Vector3[] positions={new Vector3(.65f,.08f,-.75f),new Vector3(-1.0f,.09f,.65f),new Vector3(1.25f,.07f,1.05f)};
            GameObject lotus=Node("Final_Lotus_"+i,pond+positions[i]);
            lotus.AddComponent<MeshFilter>();lotus.AddComponent<MeshRenderer>().sharedMaterials=new[]{pink,green};
            var lm=lotus.AddComponent<Final_LotusMesh>();lm.opening=.40f+i*.08f;lm.Rebuild();
            lotus.transform.rotation=Quaternion.Euler(0,i*53,0);lotus.transform.localScale=Vector3.one*(i==0?1:.7f);
            if(i==0)Label(lotus,"[기말] ⑥ 곡면 메시: 베지어 연꽃과 연잎",Vector3.up*.75f);
        }
        var water=Material("Final_StarlitWater","CG/Final/StarlitWater");
        water.SetColor("_DeepColor",new Color(.16f,.32f,.4f));water.SetFloat("_WaveStrength",.022f);
        var pr=GameObject.Find("Mid_Pond").GetComponent<MeshRenderer>();var mats=pr.sharedMaterials;mats[0]=water;pr.sharedMaterials=mats;
        var binder=pr.gameObject.AddComponent<Final_StarReflection>();binder.sky=Object.FindFirstObjectByType<Mid_StarField>();
        Label(pr.gameObject,"[기말] ⑤ 조명 2: 별빛 물결과 Phong 수면",new Vector3(0,.35f,1));
        GameObject ff=Node("Final_CurveFireflies",pond);ff.AddComponent<MeshFilter>();ff.AddComponent<MeshRenderer>().sharedMaterial=Material("Final_Firefly","CG/Final/Firefly");ff.AddComponent<Final_Fireflies>();
        Lighting(pond);
        Sky();
        Profile();
        Decal();
        Probe(pond);
        Tour(pond);
        MidLabels();
        var labelControls=new GameObject("Final_LabelControls",typeof(Final_LabelToggle));labelControls.transform.SetParent(additions,false);
        // Preserve all pre-existing lecture props as background, without grading claims.
        var oldProfile=Object.FindObjectsByType<Volume>(FindObjectsSortMode.None).Where(v=>v.sharedProfile!=null&&!AssetDatabase.GetAssetPath(v.sharedProfile).StartsWith(Root)).ToArray();
        foreach(var v in oldProfile)v.enabled=false;
        RenderSettings.fog=true;RenderSettings.fogColor=new Color(.07f,.085f,.17f);RenderSettings.fogDensity=.012f;
        RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.13f,.18f,.3f);RenderSettings.ambientEquatorColor=new Color(.08f,.11f,.18f);RenderSettings.ambientGroundColor=new Color(.055f,.065f,.09f);
        RenderSettings.reflectionIntensity=1;
        var earth=GameObject.Find("Mid_Earth");if(earth!=null){var mr=earth.GetComponent<Renderer>();var ground=Clone(mr.sharedMaterial,"Final_Ground");ground.SetColor("_BaseColor",new Color(.16f,.18f,.15f));mr.sharedMaterial=ground;}
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Debug.Log("[Final] Built "+ScenePath+". Original Mid scene and lecture assets are preserved.");
    }
    static GameObject Node(string name,Vector3 pos){var g=new GameObject(name);g.transform.SetParent(additions);g.transform.position=pos;return g;}
    static Material Material(string name,string shader)
    {
        string path=Root+"Materials/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m!=null)return m;
        var s=Shader.Find(shader);if(s==null)throw new Exception("Missing shader "+shader);
        m=new Material(s){name=name};AssetDatabase.CreateAsset(m,path);return m;
    }
    static Material Lit(string name,Color color,float metal,float smooth,Color emission)
    {
        var m=Material(name,"Universal Render Pipeline/Lit");m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metal);m.SetFloat("_Smoothness",smooth);
        if(emission.maxColorComponent>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",emission);}return m;
    }
    static Texture2D Texture(string name){return AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/"+name+".png");}
    static void Label(GameObject go,string text,Vector3 offset)
    {
        var label=go.AddComponent<Final_ObjectLabel>();var so=new SerializedObject(label);so.FindProperty("label").stringValue=text;so.FindProperty("offset").vector3Value=offset;so.ApplyModifiedPropertiesWithoutUndo();
    }
    static void Float(Object target,string property,float value){var so=new SerializedObject(target);so.FindProperty(property).floatValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
    static void Int(Object target,string property,int value){var so=new SerializedObject(target);so.FindProperty(property).intValue=value;so.ApplyModifiedPropertiesWithoutUndo();}
    static void Textures()
    {
        int n=256;
        foreach(string name in new[]{"Stone_BaseColor","Stone_Normal","Stone_AO","Wood_BaseColor","MoonCrest_Decal"})
        {
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);var px=new Color[n*n];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                float u=x/(float)n,v=y/(float)n,noise=Mathf.PerlinNoise(u*18,v*18),groove=Mathf.Pow(.5f+.5f*Mathf.Sin(u*70+Mathf.Sin(v*20)*2),12);
                Color c;
                if(name=="Stone_BaseColor")c=Color.Lerp(new Color(.46f,.43f,.36f),new Color(.78f,.74f,.63f),noise)*Mathf.Lerp(1,.82f,groove);
                else if(name=="Stone_AO")c=Color.white*Mathf.Lerp(.55f,1,1-groove*.6f);
                else if(name=="Stone_Normal")
                {float dx=Mathf.Cos(u*70+Mathf.Sin(v*20)*2)*.18f,dz=Mathf.Sin(v*20)*.1f;Vector3 normal=new Vector3(dx,dz,1).normalized;c=new Color(normal.x*.5f+.5f,normal.y*.5f+.5f,normal.z*.5f+.5f,1);}
                else if(name=="Wood_BaseColor")c=Color.Lerp(new Color(.35f,.22f,.11f),new Color(.72f,.53f,.30f),.44f+.055f*Mathf.Sin(v*180+Mathf.Sin(u*15)*1.8f)+noise*.18f);
                else
                {
                    Vector2 p=new Vector2(u-.5f,v-.5f)*2;float r=p.magnitude,a=Mathf.Atan2(p.y,p.x);
                    float ring=1-SmoothEdge(.012f,.035f,Mathf.Abs(r-.79f));
                    float inner=1-SmoothEdge(.008f,.025f,Mathf.Abs(r-.66f));
                    float rays=(1-SmoothEdge(.015f,.04f,Mathf.Abs(Mathf.Sin(a*8))))*(1-SmoothEdge(.08f,.16f,Mathf.Abs(r-.72f)));
                    float crescent=(1-SmoothEdge(.30f,.32f,p.magnitude))*SmoothEdge(.28f,.30f,(p-new Vector2(.14f,.05f)).magnitude);
                    c=new Color(.7f,.59f,.3f,Mathf.Max(ring,inner*.6f,rays,crescent)*.9f);
                }
                px[y*n+x]=c;
            }
            tex.SetPixels(px);tex.Apply();string path=Root+"Textures/"+name+".png";File.WriteAllBytes(path,tex.EncodeToPNG());Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            if(name.EndsWith("Normal")){importer.textureType=TextureImporterType.NormalMap;importer.sRGBTexture=false;}
            if(name.EndsWith("AO"))importer.sRGBTexture=false;
            importer.wrapMode=name.Contains("Decal")?TextureWrapMode.Clamp:TextureWrapMode.Repeat;importer.alphaIsTransparency=name.Contains("Decal");importer.SaveAndReimport();
        }
    }
    static float SmoothEdge(float a,float b,float x){float t=Mathf.InverseLerp(a,b,x);return t*t*(3-2*t);}
    static Vector3 Center(ProBuilderMesh mesh,Face face){Vector3 sum=Vector3.zero;foreach(int i in face.distinctIndexes)sum+=mesh.positions[i];return sum/face.distinctIndexes.Count;}
    static void BuildBench(Material wood)
    {
        var pb=ShapeGenerator.GenerateCube(PivotLocation.Center,new Vector3(2.35f,.18f,.7f));pb.name="Final_MoonBench_ProBuilder";
        pb.transform.SetParent(additions);pb.transform.position=new Vector3(-10.7f,.56f,-4.35f);pb.transform.rotation=Quaternion.Euler(0,48,0);
        // Actual face extrusions on ONE connected ProBuilder object, not stacked cubes.
        Face back=pb.faces.OrderByDescending(f=>Center(pb,f).z).First();
        pb.Extrude(new[]{back},ExtrudeMethod.FaceNormal,.16f);
        var positions=pb.positions.ToArray();
        for(int i=0;i<positions.Length;i++)if(positions[i].z>.35f&&positions[i].y>0)positions[i]+=new Vector3(0,.64f,.13f);
        pb.positions=positions;
        Face bottom=pb.faces.OrderBy(f=>Center(pb,f).y).First();
        pb.Extrude(new[]{bottom},ExtrudeMethod.FaceNormal,.45f);
        positions=pb.positions.ToArray();
        for(int i=0;i<positions.Length;i++)if(positions[i].y<-.4f){positions[i].x*=.76f;positions[i].z*=.72f;}
        pb.positions=positions;pb.ToMesh();pb.Refresh();pb.GetComponent<MeshRenderer>().sharedMaterial=wood;
        pb.gameObject.AddComponent<MeshCollider>().sharedMesh=pb.GetComponent<MeshFilter>().sharedMesh;
        Label(pb.gameObject,"[기말] ProBuilder 메시: 달맞이 벤치",Vector3.up*1.2f);
        File.WriteAllText(Root+"Evidence/ProBuilder_operations.txt","Start: Cube 2.35 x 0.18 x 0.70 m\n1. Extrude rear face +0.16 m; raise upper rear vertices +0.64 m, tilt +0.13 m.\n2. Extrude bottom face 0.45 m down.\n3. Narrow lower vertices: x *0.76, z *0.72.\nOne connected ProBuilderMesh. See Final_SceneBuilder.BuildBench.\n");
    }
    static void Light(string name,Vector3 p,Color c,float intensity,float range,LightType type=LightType.Point)
    {var l=Node(name,p).AddComponent<Light>();l.type=type;l.color=c;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;}
    static void Lighting(Vector3 pond)
    {
        foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.type==LightType.Directional){l.color=new Color(.48f,.62f,1);l.intensity=1.35f;l.transform.rotation=Quaternion.Euler(42,-32,0);l.shadows=LightShadows.Soft;}
        Light("Final_Pond_MoonFill",pond+new Vector3(0,3.8f,0),new Color(.32f,.55f,1),2.8f,11);
        Light("Final_Dial_WarmFill",new Vector3(-3.8f,2.6f,-6.8f),new Color(1,.69f,.35f),2.8f,7);
        Light("Final_Bench_WarmFill",new Vector3(-11,2.4f,-4.1f),new Color(1,.65f,.32f),2.4f,6);
        Light("Final_Lotus_SoftFill",pond+new Vector3(.5f,1.8f,-.5f),new Color(1,.66f,.63f),1.3f,4);
        foreach(var bell in Object.FindObjectsByType<Mid_WindBellMesh>(FindObjectsSortMode.None))
        {
            var r=bell.GetComponent<Renderer>();if(r==null)continue;
            Light("Final_WindBell_Accent",r.bounds.center+new Vector3(0,.3f,-.35f),new Color(.65f,.78f,1),.65f,2.5f);
        }
        foreach(var light in additions.GetComponentsInChildren<Light>())light.intensity*=1.8f;
    }
    static void Sky()
    {
        var sky=Object.FindFirstObjectByType<Mid_StarField>();if(sky==null)return;
        Float(sky,"minSize",.075f);Float(sky,"maxSize",.36f);Int(sky,"scatteredStars",4200);Int(sky,"milkyWayStars",3200);
        // Duplicate materials: never modify the Mid version through shared material refs.
        var star=Clone(sky.GetComponent<Renderer>().sharedMaterial,"Final_Stars");star.SetFloat("_SpikeStrength",.3f);star.SetFloat("_HaloStrength",.08f);sky.GetComponent<Renderer>().sharedMaterial=star;
        var dome=Object.FindFirstObjectByType<Mid_SkyDome>();var skyMat=Clone(dome.GetComponent<Renderer>().sharedMaterial,"Final_NightSky");skyMat.SetFloat("_BandIntensity",.65f);skyMat.SetFloat("_NebulaIntensity",.065f);dome.GetComponent<Renderer>().sharedMaterial=skyMat;
        var so=new SerializedObject(sky);so.FindProperty("skyMaterial").objectReferenceValue=skyMat;so.ApplyModifiedPropertiesWithoutUndo();sky.Rebuild();
    }
    static Material Clone(Material source,string name){var m=new Material(source){name=name};AssetDatabase.CreateAsset(m,Root+"Materials/"+name+".mat");return m;}
    static void Profile()
    {
        var profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,Root+"Profiles/Final_NightGarden.asset");
        var tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.ACES);
        var color=profile.Add<ColorAdjustments>(true);color.postExposure.Override(.85f);color.contrast.Override(7);color.saturation.Override(-5);color.colorFilter.Override(new Color(.94f,.97f,1));
        var vig=profile.Add<Vignette>(true);vig.intensity.Override(.18f);vig.smoothness.Override(.4f);
        var bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.06f);bloom.threshold.Override(1.6f);bloom.clamp.Override(3);
        foreach(var component in profile.components)AssetDatabase.AddObjectToAsset(component,profile);
        var volume=Node("Final_GlobalVolume",Vector3.zero).AddComponent<Volume>();volume.isGlobal=true;volume.priority=20;volume.sharedProfile=profile;
        Label(volume.gameObject,"[기말] 심화: 포스트프로세싱: 달빛 색 보정",new Vector3(-1,3,0));
    }
    static void Decal()
    {
        string graph=Root+"Shaders/Final_MoonCrestDecal.shadergraph";
        string source=AssetDatabase.FindAssets("Decal t:ShaderGraph",new[]{"Packages/com.unity.render-pipelines.universal"}).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p=>p.EndsWith("/Shaders/Decal.shadergraph"));
        if(source==null)source="Library/PackageCache/com.unity.render-pipelines.universal@7865b6b91f8a/Shaders/Decal.shadergraph";
        if(source.StartsWith("Packages/"))source=Directory.GetDirectories("Library/PackageCache","com.unity.render-pipelines.universal@*").First()+"/Shaders/Decal.shadergraph";
        File.Copy(source,graph,false);AssetDatabase.ImportAsset(graph,ImportAssetOptions.ForceSynchronousImport);
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(graph);var mat=new Material(shader){name="Final_MoonCrestDecal"};mat.SetTexture("Base_Map",Texture("MoonCrest_Decal"));mat.SetFloat("Normal_Blend",0);AssetDatabase.CreateAsset(mat,Root+"Materials/Final_MoonCrestDecal.mat");
        var d=Node("Final_MoonCrest_Decal",new Vector3(-3.7f,.8f,-7.6f)).AddComponent<DecalProjector>();d.transform.rotation=Quaternion.Euler(90,0,0);d.size=new Vector3(1.3f,1.3f,.7f);d.pivot=Vector3.zero;d.material=mat;d.drawDistance=45;
        Label(d.gameObject,"[기말] 심화: 데칼: 달과 팔방 문양",Vector3.up*.15f);
    }
    static void Probe(Vector3 pond)
    {
        var old=GameObject.Find("Mid_PondReflection");if(old!=null)old.SetActive(false);
        var probe=Node("Final_PondReflectionProbe",pond+Vector3.up*1.8f).AddComponent<ReflectionProbe>();probe.mode=ReflectionProbeMode.Realtime;probe.refreshMode=ReflectionProbeRefreshMode.OnAwake;probe.timeSlicingMode=ReflectionProbeTimeSlicingMode.AllFacesAtOnce;probe.resolution=256;probe.size=new Vector3(21,10,20);probe.center=new Vector3(0,2,0);probe.boxProjection=true;probe.farClipPlane=600;probe.backgroundColor=new Color(.035f,.05f,.12f);probe.clearFlags=ReflectionProbeClearFlags.SolidColor;probe.intensity=1;
        Label(probe.gameObject,"[기말] 심화: 반사 또는 VFX: 연못 별빛 반사",new Vector3(-1,-1.3f,0));
        probe.mode=ReflectionProbeMode.Baked;
        var flags=new System.Collections.Generic.Dictionary<GameObject,StaticEditorFlags>();
        foreach(var renderer in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {flags[renderer.gameObject]=GameObjectUtility.GetStaticEditorFlags(renderer.gameObject);GameObjectUtility.SetStaticEditorFlags(renderer.gameObject,flags[renderer.gameObject]|StaticEditorFlags.ReflectionProbeStatic);}
        var water=GameObject.Find("Mid_Pond").GetComponent<Renderer>();water.enabled=false;
        try{if(!Lightmapping.BakeReflectionProbe(probe,Root+"Textures/Final_PondReflection_Night.exr"))throw new Exception("Night reflection capture failed.");}
        finally{water.enabled=true;foreach(var pair in flags)GameObjectUtility.SetStaticEditorFlags(pair.Key,pair.Value);}
        var captured=AssetDatabase.LoadAssetAtPath<Cubemap>(Root+"Textures/Final_PondReflection_Night.exr");
        probe.customBakedTexture=captured;probe.mode=ReflectionProbeMode.Custom;
        var material=water.sharedMaterials[0];material.SetTexture("_GardenReflection",captured);material.SetVector("_GardenReflection_HDR",probe.textureHDRDecodeValues);
    }
    static void Tour(Vector3 pond)
    {
        foreach(var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)){c.enabled=false;var al=c.GetComponent<AudioListener>();if(al!=null)al.enabled=false;}
        foreach(var w in Object.FindObjectsByType<SceneWalker>(FindObjectsSortMode.None))w.enabled=false;
        var camera=Node("Final_TourCamera",new Vector3(-16,6,-18)).AddComponent<Camera>();camera.tag="MainCamera";camera.fieldOfView=55;camera.farClipPlane=900;camera.nearClipPlane=.08f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=RenderSettings.fogColor;camera.allowHDR=true;camera.gameObject.AddComponent<AudioListener>();
        var data=camera.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        var tour=camera.gameObject.AddComponent<Final_CameraTour>();
        Vector3[] poses={new Vector3(-13,4.8f,-16),new Vector3(-10.7f,3,-11.2f),new Vector3(-8,1.6f,-10.8f),new Vector3(-2.1f,2,-9.1f),new Vector3(-9,1.65f,-7.7f),new Vector3(-3.7f,2.8f,-3),new Vector3(0,2.2f,-2.9f),new Vector3(4,4,-9),new Vector3(-13,4.8f,-16)};
        Vector3[] aims={new Vector3(-3,1,-2),new Vector3(-6.8f,.4f,-6),new Vector3(-6.5f,.35f,-7.7f),new Vector3(-3.7f,.6f,-7.6f),new Vector3(-10.7f,.9f,-4.35f),new Vector3(-2.35f,3.2f,-1.35f),new Vector3(0,2.6f,1),new Vector3(0,2,0),new Vector3(-3,1,-2)};
        var route=Node("Final_CameraPath_ControlPoints",Vector3.zero).transform;tour.waypoints=new Transform[poses.Length];tour.lookTargets=aims;
        for(int i=0;i<poses.Length;i++){var g=new GameObject("Waypoint_"+i.ToString("00"));g.transform.SetParent(route);g.transform.position=poses[i];tour.waypoints[i]=g.transform;}
        tour.BuildLengths();tour.Sample(0);Label(route.gameObject,"[기말] ⑥ 카메라 경로: 물가에서 처마까지",new Vector3(0,4,0));
        tour.walker=Object.FindFirstObjectByType<SceneWalker>();if(tour.walker!=null){tour.walkingCamera=tour.walker.GetComponentInChildren<Camera>(true);if(tour.walkingCamera!=null)tour.walkingCamera.tag="MainCamera";}
    }
    static void MidLabels()
    {
        var lamp=Object.FindFirstObjectByType<Mid_StoneLampMesh>();if(lamp!=null)Label(lamp.gameObject,"[중간] ① 반복문 메시: 층을 쌓은 석등",Vector3.up*1.5f);
        var bell=Object.FindFirstObjectByType<Mid_WindBellMesh>();if(bell!=null)Label(bell.gameObject,"[중간] ④ 변환: 풍경 행렬 체인",new Vector3(-2.35f,3.8f,-1.35f));
        var sky=Object.FindFirstObjectByType<Mid_Constellations>();if(sky!=null)Label(sky.gameObject,"[중간] 추가 요소: GL 별자리",new Vector3(0,7,-1));
    }
}
