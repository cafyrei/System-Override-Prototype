public static class GameResultBus
{
    public static System.Action OnWin;
    public static System.Action OnLose;

    public static void Win() => OnWin?.Invoke();
    public static void Lose() => OnLose?.Invoke();
}