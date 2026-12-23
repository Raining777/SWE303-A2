using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
public static class CampBuild{
 [MenuItem("Trail/Build Preview")]
 public static void Run(){
 var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var camera=new GameObject("Preview Camera",typeof(Camera));camera.tag="MainCamera";camera.transform.position=new Vector3(.42f,.72f,-1.13f);camera.transform.LookAt(new Vector3(0,.12f,0));var cam=camera.GetComponent<Camera>();cam.nearClipPlane=.01f;cam.fieldOfView=38;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.08f,.13f,.2f);
 var light=new GameObject("Sun",typeof(Light));light.GetComponent<Light>().type=LightType.Directional;light.transform.rotation=Quaternion.Euler(49,-32,0);light.GetComponent<Light>().intensity=1.25f;
 var root=new GameObject("Target origin");var card=GameObject.CreatePrimitive(PrimitiveType.Quad);card.name="Preview only - 16 by 9";card.transform.SetParent(root.transform);card.transform.localScale=new Vector3(1,.5625f,1);card.transform.rotation=Quaternion.Euler(90,0,0);
 var mat=new Material(Shader.Find("Unlit/Texture"));mat.mainTexture=Resources.Load<Texture2D>("ForestTrail");AssetDatabase.CreateAsset(mat,"Assets/Target.mat");card.GetComponent<Renderer>().sharedMaterial=mat;
 var camp=new GameObject("Trail Camp",typeof(TrailCamp));camp.transform.SetParent(root.transform);PrefabUtility.SaveAsPrefabAsset(camp,"Assets/TrailCamp.prefab");
 EditorSceneManager.SaveScene(s,"Assets/CampPreview.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/CampPreview.unity",true)};
 }
}
