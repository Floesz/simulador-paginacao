using SimuladorPaginacao.Modelos;

namespace SimuladorPaginacao.Tests;

public class ReprodutorPassosTests
{
    [Fact]
    public void Comeca_sem_passos_visiveis()
    {
        var reprodutor = new ReprodutorPassos(5);

        Assert.Equal(5, reprodutor.Total);
        Assert.Equal(0, reprodutor.Visiveis);
        Assert.False(reprodutor.PodeVoltar);
        Assert.True(reprodutor.PodeAvancar);
        Assert.False(reprodutor.Terminou);
    }

    [Fact]
    public void Avancar_mostra_mais_um_passo()
    {
        var reprodutor = new ReprodutorPassos(5);

        bool avancou = reprodutor.Avancar();

        Assert.True(avancou);
        Assert.Equal(1, reprodutor.Visiveis);
        Assert.True(reprodutor.PodeVoltar);
    }

    [Fact]
    public void Avancar_no_fim_nao_passa_do_total()
    {
        var reprodutor = new ReprodutorPassos(2);
        reprodutor.Avancar();
        reprodutor.Avancar();

        bool avancou = reprodutor.Avancar();

        Assert.False(avancou);
        Assert.Equal(2, reprodutor.Visiveis);
        Assert.False(reprodutor.PodeAvancar);
    }

    [Fact]
    public void Voltar_esconde_um_passo()
    {
        var reprodutor = new ReprodutorPassos(5);
        reprodutor.Avancar();
        reprodutor.Avancar();

        bool voltou = reprodutor.Voltar();

        Assert.True(voltou);
        Assert.Equal(1, reprodutor.Visiveis);
    }

    [Fact]
    public void Voltar_no_inicio_nao_vai_abaixo_de_zero()
    {
        var reprodutor = new ReprodutorPassos(5);

        bool voltou = reprodutor.Voltar();

        Assert.False(voltou);
        Assert.Equal(0, reprodutor.Visiveis);
    }

    [Fact]
    public void Reiniciar_volta_ao_inicio()
    {
        var reprodutor = new ReprodutorPassos(5);
        reprodutor.Avancar();
        reprodutor.Avancar();
        reprodutor.Avancar();

        reprodutor.Reiniciar();

        Assert.Equal(0, reprodutor.Visiveis);
        Assert.False(reprodutor.PodeVoltar);
    }

    [Fact]
    public void Terminou_so_quando_todos_os_passos_estao_visiveis()
    {
        var reprodutor = new ReprodutorPassos(2);
        Assert.False(reprodutor.Terminou);

        reprodutor.Avancar();
        Assert.False(reprodutor.Terminou);

        reprodutor.Avancar();
        Assert.True(reprodutor.Terminou);
    }

    [Fact]
    public void Sem_passos_nao_avanca_e_nao_termina()
    {
        var reprodutor = new ReprodutorPassos(0);

        Assert.False(reprodutor.PodeAvancar);
        Assert.False(reprodutor.PodeVoltar);
        Assert.False(reprodutor.Terminou);
        Assert.False(reprodutor.Avancar());
    }

    [Fact]
    public void Total_negativo_lanca_excecao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReprodutorPassos(-1));
    }

    [Fact]
    public void Ida_e_volta_retorna_ao_inicio()
    {
        var reprodutor = new ReprodutorPassos(5);

        for (int i = 0; i < 3; i++) reprodutor.Avancar();
        for (int i = 0; i < 3; i++) reprodutor.Voltar();

        Assert.Equal(0, reprodutor.Visiveis);
    }
}
