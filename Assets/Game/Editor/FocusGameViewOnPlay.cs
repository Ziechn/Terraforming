using System;
using UnityEditor;

// Gives the Game view keyboard and mouse focus as soon as Play mode starts,
// so the cursor lock applies without having to click the Game view first.
[InitializeOnLoad]
public static class FocusGameViewOnPlay
{
	static FocusGameViewOnPlay()
	{
		EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
	}

	static void OnPlayModeStateChanged(PlayModeStateChange state)
	{
		if (state != PlayModeStateChange.EnteredPlayMode)
		{
			return;
		}

		Type gameViewType = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
		if (gameViewType != null)
		{
			EditorWindow.FocusWindowIfItsOpen(gameViewType);
		}
	}
}
