using EngenhariaDotnet.MemoriaPerformance;
using Xunit;

namespace EngenhariaDotnet.MemoriaPerformance.Tests;

public sealed class MemoriaPerformanceTests
{
    [Theory]
    [InlineData("42|10.50|true")]
    [InlineData("7|-3.25|false")]
    [InlineData("2147483647|0|true")]
    [InlineData("-2147483648|10.50|false")]
    [InlineData(" 42 | 10.50 | TRUE ")]
    public void Parser_com_span_preserva_o_comportamento(string linha)
    {
        var convencional = Processamento.InterpretarComStrings(linha);
        var comSpan = Processamento.InterpretarComSpan(linha.AsSpan());

        Assert.Equal(convencional, comSpan);
    }

    [Theory]
    [InlineData("")]
    [InlineData("42")]
    [InlineData("42|10.50")]
    [InlineData("42|10.50|true|extra")]
    [InlineData("42|10.50|true|")]
    [InlineData("42||10.50|true")]
    [InlineData("|10.50|true")]
    [InlineData("42||true")]
    [InlineData("42|10.50|")]
    [InlineData("id|10.50|true")]
    [InlineData("42|valor|true")]
    [InlineData("42|10.50|sim")]
    public void Parsers_rejeitam_o_mesmo_formato_invalido(string linha)
    {
        Assert.Throws<FormatException>(() => Processamento.InterpretarComStrings(linha));
        Assert.Throws<FormatException>(() => Processamento.InterpretarComSpan(linha.AsSpan()));
    }

    [Theory]
    [InlineData("2147483648|10.50|true")]
    [InlineData("-2147483649|10.50|true")]
    [InlineData("42|79228162514264337593543950336|true")]
    public void Parsers_rejeitam_o_mesmo_estouro_numerico(string linha)
    {
        Assert.Throws<OverflowException>(() => Processamento.InterpretarComStrings(linha));
        Assert.Throws<OverflowException>(() => Processamento.InterpretarComSpan(linha.AsSpan()));
    }

    [Fact]
    public async Task Memory_pode_ser_preservado_durante_suspensao()
    {
        ReadOnlyMemory<int> dados = new[] { 1, 2, 3 };

        var soma = await Processamento.SomarDepoisDeAguardarAsync(dados);

        Assert.Equal(6, soma);
    }

    [Fact]
    public async Task Span_pode_ser_usado_em_bloco_que_nao_cruza_await_no_CSharp_moderno()
    {
        ReadOnlyMemory<byte> dados = new byte[] { 0x2A, 0x01 };

        var cabecalho = await Processamento.LerCabecalhoAntesDeAguardarAsync(dados);

        Assert.Equal(0x2A, cabecalho);
    }

    [Fact]
    public void Buffer_alugado_tem_o_mesmo_resultado_do_processamento_direto()
    {
        var dados = new[] { 1, 2, 3, 4 };

        Assert.Equal(Processamento.Somar(dados), Processamento.SomarComBufferAlugado(dados));
    }
}
