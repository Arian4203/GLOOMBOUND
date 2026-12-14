using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
public static class GloomboundCampaignSetup {
 [MenuItem("GLOOMBOUND/Create Campaign Scene")]
 public static void Create(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;const string path="Assets/Scenes/GloomboundCampaign.unity";var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorSceneManager.SaveScene(scene,path);var scenes=EditorBuildSettings.scenes.Where(s=>s.path!=path).ToList();scenes.Insert(0,new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=scenes.ToArray();Debug.Log("Campaign ready. Press Play.");}
}
