using Godot;

public partial class PauseMenu : Control
{
    private const string MainMenuScenePath =
        "res://Game/Data/Scenes/MainMenu/MainMenu.tscn";

    private Button _resumeButton;
    private Button _mainMenuButton;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.WhenPaused;

        _resumeButton = GetNode<Button>(
            "VBoxContainer/ResumeButton"
        );

        _mainMenuButton = GetNode<Button>(
            "VBoxContainer/MainMenuButton"
        );

        _resumeButton.Pressed += OnResumeButtonPressed;
        _mainMenuButton.Pressed += OnMainMenuButtonPressed;

        Hide();
    }

    private void OnResumeButtonPressed()
    {
        Hide();
        GetTree().Paused = false;
    }

    private void OnMainMenuButtonPressed()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile(MainMenuScenePath);
    }

    public void OpenPauseMenu()
    {
        Show();
        GetTree().Paused = true;
    }

    public void ClosePauseMenu()
    {
        Hide();
        GetTree().Paused = false;
    }
}