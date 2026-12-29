using Godot;
using System;

namespace gm.core;

[GlobalClass]
public abstract partial class BaseGameMode : Node
{
	public bool IsActive
	{
		get; private set;
	}

	public override void _Ready()
	{
		SetActiveProcessing(IsActive);
	}

	public override void _Process(double delta)
	{
	}

	public virtual void OnEntered()
	{
		IsActive = true;
		SetActiveProcessing(IsActive);
	}

	public virtual void OnExited()
	{
		IsActive = false;
		SetActiveProcessing(IsActive);
	}

	private void SetActiveProcessing(bool enabled)
	{
		SetProcess(enabled);
		SetPhysicsProcess(enabled);
		SetProcessInput(enabled);
		SetProcessUnhandledInput(enabled);
	}
}
