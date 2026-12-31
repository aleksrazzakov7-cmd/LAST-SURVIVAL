using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using RustMobile;
namespace RustMobile.Editor {
 public static class BuildRustMobile {
  [MenuItem("Rust Mobile/Build Prototype Scene")]
  public static void CreateScene(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);RenderSettings.ambientLight=new Color(.48f,.5f,.53f);
   var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);ground.name="Polygon Ground";ground.transform.localScale=new Vector3(8,1,8);ground.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.28f,.3f,.25f));
   for(int i=0;i<8;i++){var w=GameObject.CreatePrimitive(PrimitiveType.Cube);w.name="Training cover";w.transform.position=new Vector3(-12+i*3,1,18+(i%2)*5);w.transform.localScale=new Vector3(2,2,1);w.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.35f,.36f,.34f));}
   var p=new GameObject("Player");p.transform.position=new Vector3(0,1,0);var cc=p.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.35f;cc.center=new Vector3(0,.9f,0);
   var co=new GameObject("Player Camera");co.transform.SetParent(p.transform,false);co.transform.localPosition=new Vector3(0,1.55f,0);var cam=co.AddComponent<Camera>();cam.fieldOfView=75;co.AddComponent<AudioListener>();
   var gun=GameObject.CreatePrimitive(PrimitiveType.Cube);gun.name="Temporary revolver placeholder";gun.transform.SetParent(co.transform,false);gun.transform.localPosition=new Vector3(.28f,-.24f,.48f);gun.transform.localScale=new Vector3(.16f,.14f,.42f);gun.GetComponent<Collider>().enabled=false;gun.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.12f,.13f,.14f));
   var pc=p.AddComponent<RustMobilePlayer>();pc.body=cc;pc.cam=cam;pc.weapon=gun.transform;
   var bot=GameObject.CreatePrimitive(PrimitiveType.Capsule);bot.name="Blue training bot";bot.transform.position=new Vector3(0,1,14);bot.GetComponent<Renderer>().sharedMaterial=Mat(new Color(.05f,.35f,.95f));bot.AddComponent<RustTarget>();
   var sun=new GameObject("Sun");var l=sun.AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.1f;sun.transform.rotation=Quaternion.Euler(50,-30,0);
   Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(scene,"Assets/Scenes/RustMobilePrototype.unity");
  }
  static Material Mat(Color c){var m=new Material(Shader.Find("Standard"));m.color=c;return m;}
  public static void BuildAndroid(){CreateScene();EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/RustMobilePrototype.unity",true)};PlayerSettings.productName="Rust Mobile Prototype";PlayerSettings.companyName="LAST-SURVIVAL";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android);var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/RustMobilePrototype.unity"},locationPathName="Build/Rust-Mobile.apk",target=BuildTarget.Android,options=BuildOptions.None});if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Android build failed: "+report.summary.result);}
 }
}