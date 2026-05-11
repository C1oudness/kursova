namespace kursach.Core
{
    public interface IInversionAlgorithm
    {
        string Name { get; }
        InversionResult Invert(Matrix input);
    }
}