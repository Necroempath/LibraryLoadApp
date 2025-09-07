using System;

namespace LibraryLoadApp.Services;

public class Loader
{
    private bool _inProcess;

    public string Message { get; init; }
    
    public Action Start { get; init; }

    public Loader(string message, Action start)
    {
        Message = message;
        Start = start;
    }
}