namespace Hokm
{
    // نوع کارت (رتبه)
    public enum CardType
    {
        Number = 0,   // 2..10
        Jack = 1,
        Queen = 2,
        King = 3,
        Ace = 4
    }

    // خال (Claw)
    public enum CardSuit
    {
        Spades = 0, // پیک
        Hearts = 1, // دل
        Diamonds = 2, // خشت
        Clubs = 3  // گشنیز
    }

    public enum GamePhase
    {
        Idle,
        Dealing,
        ChoosingHakem,
        Playing,
        TrickEnd,
        RoundEnd,
        GameEnd
    }

    public enum GameMode
    {
        TwoPlayer,
        FourPlayer
    }

    public enum AiDifficulty
    {
        Random = 0,
        Easy = 1,
        Medium = 2,
        Hard = 3
    }
}