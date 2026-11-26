using System.Net.NetworkInformation;

namespace GameAIToolkit.Client.Components.Interface;

public record Step<TState> (string Kind, string Message, int CodeLine, TState State);

public interface IRecorder<TState>
{
    void Record(string Kind, string Message, int CodeLine, TState State);
} 

public class ListRecorder<TState> : IRecorder<TState> {
    private readonly List<Step<TState>> _steps = new();
    public IReadOnlyList<Step<TState>> Steps => _steps;

    public void Record(string Kind, string Message, int CodeLine, TState State)
    {
        _steps.Add(new Step<TState>(Kind, Message, CodeLine, State));
    }
}

