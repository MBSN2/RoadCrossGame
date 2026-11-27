using Godot;
using System;

public partial class Title : Control
{
	Label ScoreLabel;

	public override void _Ready()
	{
		var globalData = GetNode<GlobalData>("/root/GlobalData");
		ScoreLabel = GetNode<Label>("ScoreCard");
		ScoreLabel.Text = $"High Score: {globalData.Score}";
	}

	public override void _Process(double delta)
	{
		if(Input.IsActionJustPressed("TitleScreenContinue"))
		{
			GetTree().ChangeSceneToFile("res://Scenes/game.tscn");
		}
	}
}
