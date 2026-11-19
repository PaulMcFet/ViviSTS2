
using Godot;

public partial class ViviAnimationController : Node2D
{
	private AnimatedSprite2D _sprite = null!;

	private bool _isTranceActive;

	public override void _Ready()
	{
		GD.Print("[ViviMod] Animation controller loaded!");

		_sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

		// Listen for the end of non-looping animations.
		_sprite.AnimationFinished += OnAnimationFinished;

		// Begin in normal Idle.
		_sprite.Play("Idle");
	}

	public void StartTrance()
	{
		if (_isTranceActive)
			return;

		_isTranceActive = true;

		GD.Print("[ViviMod] Starting Trance animation");

		_sprite.Play("Transform into Trance");
	}

	private void OnAnimationFinished()
	{
		if (!_isTranceActive)
			return;

		if (_sprite.Animation == "Transform into Trance")
		{
			GD.Print("[ViviMod] Switching to Trance Idle");

			_sprite.Play("Trance Idle");
		}
	}

	public void EndTrance()
	{
		if (!_isTranceActive)
			return;

		_isTranceActive = false;

		GD.Print("[ViviMod] Ending Trance animation");

		_sprite.Play("Idle");
	}

	public override void _ExitTree()
	{
		if (_sprite != null)
			_sprite.AnimationFinished -= OnAnimationFinished;
	}
}
