namespace TMPSLabs.Lab4.Domain.Prototypes;

public interface IPrototype<out T>
{
    T Clone();
}
