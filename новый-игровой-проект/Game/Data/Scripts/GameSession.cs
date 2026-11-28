using Godot;

public partial class GameSession : Node3D
{
    private PauseMenu _pauseMenu;

    public override void _Ready()
    {
        _pauseMenu = GetNode<PauseMenu>("PauseMenu");

        GetTree().Paused = false;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("pause"))
        {
            if (_pauseMenu.Visible)
            {
                _pauseMenu.ClosePauseMenu();
            }
            else
            {
                _pauseMenu.OpenPauseMenu();
            }

            GetViewport().SetInputAsHandled();
        }
    }
}