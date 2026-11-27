using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export]
	public float Speed { get; set; } = 2000.0f;

	Vector2 direction = Vector2.Zero;
	AnimatedSprite2D guy;

	public override void _Ready()
	{
        guy = GetNode<AnimatedSprite2D>("Guy");
    }

	public override void _PhysicsProcess(double delta)
	{
        direction = Input.GetVector("left", "right", "up", "down");
        Velocity = direction * Speed;
		MoveAndSlide();
		Animation();

    }

	private void Animation()
	{
		if(direction != Vector2.Zero)
		{
			guy.FlipH = direction.X > 0;
			if(direction.X != 0)
			{
				guy.Animation = "WalkLeftOrRight";
			}
			else
			{
				if (direction.Y > 0) guy.Animation = "WalkDown";
				else guy.Animation = "WalkUp";
			}
		}
		else
		{
			guy.Frame = 0;
		}
	}
}
