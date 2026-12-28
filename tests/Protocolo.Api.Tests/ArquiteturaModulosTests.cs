using NetArchTest.Rules;

namespace Protocolo.Api.Tests;

public class ArquiteturaModulosTests
{
    private const string NamespaceModulos = "Protocolo.Api.Modulos";
    private static readonly string[] Modulos =
    [
        "Acesso", "Cadastros", "Solicitacoes", "Arquivos",
        "Fluxo", "PrazosNotificacoes", "Relatorios", "Revisao"
    ];
    private static readonly string[] CamadasInternas = ["Dominio", "Aplicacao", "Endpoints"];

    private static readonly System.Reflection.Assembly Api = typeof(Program).Assembly;

    public static TheoryData<string> TodosOsModulos() => new(Modulos);

    [Theory]
    [MemberData(nameof(TodosOsModulos))]
    public void Modulo_PossuiTiposEAsTresCamadas(string modulo)
    {
        foreach (var camada in CamadasInternas)
        {
            var pasta = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..",
                "src", "Protocolo.Api", "Modulos", modulo, camada);
            Assert.True(Directory.Exists(pasta), $"Pasta ausente: Modulos/{modulo}/{camada}");
        }

        var tipos = Types.InAssembly(Api).That().ResideInNamespaceStartingWith($"{NamespaceModulos}.{modulo}").GetTypes();
        Assert.NotEmpty(tipos);
    }

    [Theory]
    [MemberData(nameof(TodosOsModulos))]
    public void Modulo_NaoReferencia_InteriorDeOutrosModulos(string modulo)
    {
        var interiorDeOutros = Modulos
            .Where(outro => outro != modulo)
            .SelectMany(outro => CamadasInternas.Select(camada => $"{NamespaceModulos}.{outro}.{camada}"))
            .ToArray();

        var resultado = Types.InAssembly(Api)
            .That().ResideInNamespaceStartingWith($"{NamespaceModulos}.{modulo}")
            .ShouldNot().HaveDependencyOnAny(interiorDeOutros)
            .GetResult();

        Assert.True(resultado.IsSuccessful, Falhas(resultado));
    }

    [Fact]
    public void Revisao_NaoDependeDeNenhumOutroModulo()
    {
        var outrosModulos = Modulos
            .Where(m => m != "Revisao")
            .Select(m => $"{NamespaceModulos}.{m}")
            .ToArray();

        var resultado = Types.InAssembly(Api)
            .That().ResideInNamespaceStartingWith($"{NamespaceModulos}.Revisao")
            .ShouldNot().HaveDependencyOnAny(outrosModulos)
            .GetResult();

        Assert.True(resultado.IsSuccessful, Falhas(resultado));
    }

    private static string Falhas(TestResult resultado) =>
        "Violações: " + string.Join(", ", resultado.FailingTypeNames ?? []);
}
