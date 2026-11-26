using Godot;
using System;

public partial class Car : Area2D
{
	Sprite2D car;
	Vector2 direction = Vector2.Left;
	int speed = 100;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		car = GetNode<Sprite2D>("Car");
		if (Position.X < 0)
		{
			direction.X = 1;
			car.FlipH = true;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Position += direction * speed * (float)delta;
	}

	public void _OnBodyEntered(Node2D node)
	{
		GD.Print(node.Name);
		if(node.IsInGroup("Map_Boundary"))
		{
			QueueFree();
		}
	}
}
