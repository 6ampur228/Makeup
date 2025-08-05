using System;

public class UIStaticEvents
{
    public static event Action<BookTabButton> AnotherTabButtonClicked;

    public static void CallAnotherTabButtonClicked(BookTabButton caller)
    {
        AnotherTabButtonClicked?.Invoke(caller);
    }
}