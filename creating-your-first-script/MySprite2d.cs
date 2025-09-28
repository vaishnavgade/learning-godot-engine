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
	* For custom signals
	* https://docs.godotengine.org/en/stable/getting_started/step_by_step/signals.html#custom-signals
	*/
	public override void _Ready()
	{
		var timer = GetNode<Timer>("Timer");
		timer.Timeout += OnTimerTimeout;
	}
	
	private void OnTimerTimeout()
	{
		Visible = !Visible;
	}
	
	/*
	* We can use the _process() virtual function of the Node class. 
	* If you define it in any class that extends the Node class, like Sprite2D, 
	* Godot will call the function every frame and pass it an argument named delta, 
	* the time elapsed since the last frame.
	*/
	public override void _Process(double delta)
	{
		Rotation += _angularSpeed * (float)delta;
		var velocity = Vector2.Up.Rotated(Rotation) * _speed;
		Position += velocity * (float)delta;
	}
	
	private void OnButtonPressed()
	{
		SetProcess(!IsProcessing());
	}
}
