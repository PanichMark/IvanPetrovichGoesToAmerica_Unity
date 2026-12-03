using System.Linq;
using UnityEditor;
using UnityEngine;

public class StripPositionAndScaleAnimationCurves : AssetPostprocessor
{
	void OnPostprocessAnimation(GameObject root, AnimationClip clip)
	{
		// Изначально stripRoot = true для всех FBX (пока галочка не снята)
		bool stripRoot = !AssetDatabase.GetLabels(assetImporter).Contains("KeepRoot");

		foreach (var binding in AnimationUtility.GetCurveBindings(clip))
		{
			// Если stripRoot == false, пропускаем кость Root (не удаляем её данные)
			if (!stripRoot && (binding.path == "Root" || binding.path.EndsWith("/Root")))
				continue;

			if (binding.propertyName.StartsWith("m_LocalPosition") ||
				binding.propertyName.StartsWith("m_LocalScale"))
			{
				AnimationUtility.SetEditorCurve(clip, binding, null);
			}
		}
	}
}

[InitializeOnLoad]
public static class RootStripInspectorUI
{
	static RootStripInspectorUI()
	{
		Editor.finishedDefaultHeaderGUI += OnPostHeaderGUI;
	}

	private static void OnPostHeaderGUI(Editor editor)
	{
		if (editor.target is ModelImporter importer)
		{
			var labels = AssetDatabase.GetLabels(importer).ToList();

			// Изначально true для всех FBX
			bool stripRoot = !labels.Contains("KeepRoot");

			EditorGUILayout.Space(4);
			EditorGUI.BeginChangeCheck();

			bool newStripRoot = EditorGUILayout.Toggle("Strip Root Position/Scale", stripRoot);

			if (EditorGUI.EndChangeCheck())
			{
				if (!newStripRoot && !labels.Contains("KeepRoot"))
					labels.Add("KeepRoot");
				else if (newStripRoot)
					labels.Remove("KeepRoot");

				AssetDatabase.SetLabels(importer, labels.ToArray());
				importer.SaveAndReimport();
			}
		}
	}
}
