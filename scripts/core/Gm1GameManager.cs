using Godot;
using gm.core;

namespace gm1.core;

public partial class Gm1GameManager : BaseGameManager
{
	private const string TAVERN_GAME_MODE_KEY = "TAVERN";

	public override void _Ready()
	{
		InitializeGameModes();

		SetGameMode(TAVERN_GAME_MODE_KEY);
	}

	public override void _Process(double delta)
	{
	}

	protected override void InitializeGameModes()
	{
		base.InitializeGameModes();

		m_gameModes[TAVERN_GAME_MODE_KEY] = new TavernGameMode();
	}
}
