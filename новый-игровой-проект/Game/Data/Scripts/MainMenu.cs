using Godot;

public partial class MainMenu : Control
{
    private const string GameScenePath =
        "res://Game/Data/Scenes/Session/GameSession.tscn";

    private Button _startButton;
    private Button _quitButton;

    public override void _Ready()
    {
        GetTree().Paused = false;

        _startButton = GetNode<Button>(
            "CenterContainer/MenuButtons/StartButton"
        );

        _quitButton = GetNode<Button>(
            "CenterContainer/MenuButtons/QuitButton"
        );

        _startButton.Pressed += OnStartButtonPressed;
        _quitButton.Pressed += OnQuitButtonPressed;
    }

    private void OnStartButtonPressed()
    {
        GetTree().Paused = false;

        Error result = GetTree().ChangeSceneToFile(GameScenePath);

        if (result != Error.Ok)
        {
            GD.PushError(
                $"Не удалось открыть игровую сцену: {GameScenePath}"
            );
        }
    }

    private void OnQuitButtonPressed()
    {
        GetTree().Quit();
    }
}