using Godot;
using System;

public partial class Game : Node2D
{
	private PackedScene car_scene;
	private Node2D objects;
	private Label ScoreLabel;
	private GlobalData globalData;
	private int score;

	public override void _Ready()
	{
		car_scene = GD.Load<PackedScene>("res://scenes/car.tscn");
		objects = GetNode<Node2D>("Objects");
		ScoreLabel = GetNode<Label>("CanvasLayer/ScoreLabel");
		globalData = GetNode<GlobalData>("/root/GlobalData");
	}

	public override void _Process(double delta)
	{

	}

	public void _OnFinishArea2DBodyEntered(Node2D node)
	{
		CallDeferred(nameof(ChangeSceneToTitle));
	}

	public void _OnCarTimerTimeout()
	{
		var car = car_scene.Instantiate() as Area2D;
		var pos_marker = GetNode<Node2D>("CarStartPositions").GetChildren().PickRandom() as Marker2D;
		car.Position = pos_marker.Position;
		objects.AddChild(car);
		car.BodyEntered += GoToTitle;
	}

    public void _OnScoreTimerTimeout()
	{
		++score;
		ScoreLabel.Text = $"Score: {score}";
	}

    private void GoToTitle(Node2D body)
    {
		if (body.Name == "Player")
		{
			CallDeferred(nameof(ChangeSceneToTitle));
		}
    }

	private void ChangeSceneToTitle()
	{
		GetTree().ChangeSceneToFile("res://Scenes/title.tscn");
		if (score > globalData.Score)
		{
			globalData.Score = score;
		}
	}
} 