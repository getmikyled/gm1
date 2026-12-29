using Godot;
using System.Collections.Generic;

namespace gm.core;

[GlobalClass]
public partial class BaseGameManager : Node
{
	public static BaseGameManager Instance { get; private set; }

	protected BaseGameMode m_currentGameMode;
	protected Dictionary<string, BaseGameMode> m_gameModes;

	public override void _Ready()
	{
		Instance = this;
	}

	public void SetGameMode(string gameMode)
	{
#if DEBUG
		GD.Print($"Game Mode set to {gameMode}");
#endif

		// Exit current game mode
		m_currentGameMode?.OnExited();

		// Enter new game mode
		m_currentGameMode = m_gameModes[gameMode];
		m_currentGameMode.OnEntered();
	}

	protected virtual void InitializeGameModes()
	{
		m_gameModes = new Dictionary<string, BaseGameMode>();
	}
}
