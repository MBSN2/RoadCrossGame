using Godot;
using System;

public partial class Game : Node2D
{
	private PackedScene car_scene;
	private Node2D objects;
	private Label ScoreLabel;
	private int score;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		car_scene = GD.Load<PackedScene>("res://scenes/car.tscn");
		objects = GetNode<Node2D>("Objects");
		ScoreLabel = GetNode<Label>("CanvasLayer/ScoreLabel");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

    private void GoToTitle(Node2D body)
    {
		GD.Print("collision");
    }

    public void _OnArea2DBodyEntered(Node2D node)
	{
		GD.Print(node);
		GD.Print("Body Entered");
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
} 