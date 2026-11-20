namespace TMPSLabs.Lab3.Domain.Prototypes;

public interface IPrototype<out T>
{
    T Clone();
}
