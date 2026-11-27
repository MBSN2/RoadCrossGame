using Godot;
using System;

public partial class GlobalData : Node
{
	public int Score { get; set; }

	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
		//GD.Print(Score);
	}
}
