namespace Protocolo.Api.Compartilhado;

public sealed record Erro(string Codigo, string Mensagem);

public sealed class Result<T>
{
    private readonly T? _valor;
    private readonly Erro? _erro;

    private Result(T valor)
    {
        _valor = valor;
        Sucesso = true;
    }

    private Result(Erro erro)
    {
        _erro = erro;
    }

    public bool Sucesso { get; }

    public bool Falha => !Sucesso;

    public T Valor => Sucesso
        ? _valor!
        : throw new InvalidOperationException("Resultado de falha não possui valor.");

    public Erro Erro => Falha
        ? _erro!
        : throw new InvalidOperationException("Resultado de sucesso não possui erro.");

    public static Result<T> Ok(T valor) => new(valor);

    public static Result<T> Fail(Erro erro) => new(erro);

    public static Result<T> Fail(string codigo, string mensagem) => new(new Erro(codigo, mensagem));
}
