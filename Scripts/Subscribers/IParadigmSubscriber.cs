namespace Typhon.Scripts.Subscribers;

public interface IParadigmSubscriber
{
    bool Deepered();
    Task OnParadigmDeeper();
}