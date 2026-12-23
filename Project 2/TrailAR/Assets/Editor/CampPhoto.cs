using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public class CampPhoto {
public static void Run(){
EditorSceneManager.OpenScene("Assets/CampPreview.unity");
var camp=Object.FindObjectOfType<TrailCamp>();camp.SendMessage("Start");
var cam=Camera.main;var rt=new RenderTexture(1280,800,24);rt.antiAliasing=4;cam.targetTexture=rt;
cam.Render();RenderTexture.active=rt;var t=new Texture2D(1280,800,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1280,800),0,0);t.Apply();
System.IO.File.WriteAllBytes("../CampPreview.png",t.EncodeToPNG());RenderTexture.active=null;cam.targetTexture=null;rt.Release();
}}
