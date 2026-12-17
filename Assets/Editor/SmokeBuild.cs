using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;
public static class SmokeBuild {
 public static void Build() {
  var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
  GameObject.CreatePrimitive(PrimitiveType.Cube);
  EditorSceneManager.SaveScene(scene,"Assets/Smoke.unity");
  PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes=new[]{"Assets/Smoke.unity"},locationPathName="build/WebGL",target=BuildTarget.WebGL,options=BuildOptions.None });
  if(report.summary.result!=BuildResult.Succeeded) throw new Exception("WebGL build failed");
 }
}
