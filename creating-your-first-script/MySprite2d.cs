using Godot;
using System;

public partial class MySprite2d : Sprite2D
{
	// Movement speed in pixel per second
	private float _speed = 400;
	/*
	* Angular speed in radians per second
	* Angles in Godot work in radians by default, but you have built-in functions and properties available
	* if you prefer to calculate angles in degrees instead.
	*/ 
	private float _angularSpeed = Mathf.Pi;
	
	/*
	* We can use the _process() virtual function of the Node class. 
	* If you define it in any class that extends the Node class, like Sprite2D, 
	* Godot will call the function every frame and pass it an argument named delta, 
	* the time elapsed since the last frame.
	*/
	public override void _Process(double delta)
	{
		var direction = 0;
		if (Input.IsActionPressed("ui_left"))
		{
			direction = -1;
		}
		if (Input.IsActionPressed("ui_right"))
		{
			direction = 1;
		}
		
		Rotation += _angularSpeed * direction * (float)delta;
		
		// Add Movement/Velocity only with User Input
		var velocity = Vector2.Zero;
		if (Input.IsActionPressed("ui_up"))
		{
			velocity = Vector2.Up.Rotated(Rotation) * _speed;
		}

		Position += velocity * (float)delta;
	}
}
