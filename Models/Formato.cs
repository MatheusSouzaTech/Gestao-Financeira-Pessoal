using System.Globalization;

namespace Gestao_Financeiras.Models;

/// <summary>
/// Formatacao de exibicao centralizada. A cultura e fixada em pt-BR para que o
/// visual nao mude conforme a configuracao do dispositivo.
/// </summary>
public static class Formato
{
    private static readonly CultureInfo Br = CultureInfo.GetCultureInfo("pt-BR");

    public static string Moeda(decimal valor) => valor.ToString("C2", Br);

    /// <summary>Moeda sem casas decimais, para KPIs e eixos de grafico.</summary>
    public static string MoedaCurta(decimal valor) => valor switch
    {
        >= 1_000_000 or <= -1_000_000 => (valor / 1_000_000).ToString("C1", Br) + " mi",
        >= 1_000 or <= -1_000 => (valor / 1_000).ToString("C1", Br) + " mil",
        _ => valor.ToString("C0", Br)
    };

    public static string Numero(decimal valor, int decimais = 2) =>
        valor.ToString("N" + decimais, Br);

    /// <summary>Percentual sempre com sinal explicito, como em cotacoes.</summary>
    public static string Percentual(decimal valor, int decimais = 2) =>
        valor.ToString("+0." + new string('0', decimais) + ";-0." + new string('0', decimais), Br) + "%";

    public static string Data(DateOnly data) => data.ToString("dd/MM/yyyy", Br);

    public static string DataCurta(DateOnly data) => data.ToString("dd/MM", Br);

    public static string MesAno(DateOnly data) => data.ToString("MMM/yyyy", Br);

    /// <summary>Tempo relativo curto ("agora", "12 min", "3 h", "2 d").</summary>
    public static string TempoRelativo(DateTime momento)
    {
        var decorrido = DateTime.Now - momento;
        return decorrido switch
        {
            { TotalMinutes: < 1 } => "agora",
            { TotalMinutes: < 60 } => $"{(int)decorrido.TotalMinutes} min",
            { TotalHours: < 24 } => $"{(int)decorrido.TotalHours} h",
            _ => $"{(int)decorrido.TotalDays} d"
        };
    }

    /// <summary>Classe de cor conforme o sinal do valor (convencao de mercado).</summary>
    public static string ClasseVariacao(decimal valor) =>
        valor > 0 ? "c-alta" : valor < 0 ? "c-baixa" : "c-suave";

    public static string SetaVariacao(decimal valor) =>
        valor > 0 ? "▲" : valor < 0 ? "▼" : "—";

    public static string Rotulo(TipoDespesa tipo) => tipo switch
    {
        TipoDespesa.Fixa => "Fixa",
        TipoDespesa.Variavel => "Variável",
        TipoDespesa.Cartao => "Cartão",
        TipoDespesa.Assinatura => "Assinatura",
        TipoDespesa.Imposto => "Imposto",
        _ => tipo.ToString()
    };

    public static string Rotulo(StatusPagamento status) => status switch
    {
        StatusPagamento.Pago => "Pago",
        StatusPagamento.Pendente => "Pendente",
        StatusPagamento.Atrasado => "Atrasado",
        _ => status.ToString()
    };

    public static string Rotulo(FormaPagamento forma) => forma switch
    {
        FormaPagamento.Debito => "Débito",
        FormaPagamento.Credito => "Crédito",
        FormaPagamento.Pix => "Pix",
        FormaPagamento.Boleto => "Boleto",
        FormaPagamento.Dinheiro => "Dinheiro",
        _ => forma.ToString()
    };

    public static string Rotulo(TipoConta tipo) => tipo switch
    {
        TipoConta.ContaCorrente => "Conta corrente",
        TipoConta.Poupanca => "Poupança",
        TipoConta.Cartao => "Cartão de crédito",
        TipoConta.Carteira => "Carteira",
        TipoConta.Investimento => "Investimento",
        _ => tipo.ToString()
    };

    public static string Rotulo(Sentimento sentimento) => sentimento switch
    {
        Sentimento.Positivo => "Alta",
        Sentimento.Negativo => "Baixa",
        _ => "Neutro"
    };

    /// <summary>Cor de fundo/texto do badge de status de pagamento.</summary>
    public static string ClasseStatus(StatusPagamento status) => status switch
    {
        StatusPagamento.Pago => "f-alta",
        StatusPagamento.Atrasado => "f-baixa",
        _ => "f-ambar"
    };

    public static string ClasseSentimento(Sentimento sentimento) => sentimento switch
    {
        Sentimento.Positivo => "f-alta",
        Sentimento.Negativo => "f-baixa",
        _ => "f-ciano"
    };

    public static string Rotulo(TipoContaCasa tipo) => tipo switch
    {
        TipoContaCasa.Agua => "Água",
        TipoContaCasa.Energia => "Energia elétrica",
        TipoContaCasa.Gas => "Gás",
        TipoContaCasa.Internet => "Internet",
        TipoContaCasa.Telefone => "Telefone / celular",
        TipoContaCasa.Aluguel => "Aluguel",
        TipoContaCasa.Condominio => "Condomínio",
        TipoContaCasa.Streaming => "TV e streaming",
        TipoContaCasa.Mercado => "Mercado",
        TipoContaCasa.Limpeza => "Limpeza e diarista",
        TipoContaCasa.Escola => "Escola",
        TipoContaCasa.Seguro => "Seguro residencial",
        TipoContaCasa.Manutencao => "Manutenção",
        TipoContaCasa.Outros => "Outros",
        _ => tipo.ToString()
    };

    public static string Rotulo(Recorrencia recorrencia) => recorrencia switch
    {
        Recorrencia.Mensal => "Mensal",
        Recorrencia.Bimestral => "Bimestral",
        Recorrencia.Trimestral => "Trimestral",
        Recorrencia.Semestral => "Semestral",
        Recorrencia.Anual => "Anual",
        Recorrencia.Avulsa => "Avulsa",
        _ => recorrencia.ToString()
    };

    /// <summary>Quantos meses separam duas cobrancas da mesma conta.</summary>
    public static int MesesEntreCobrancas(Recorrencia recorrencia) => recorrencia switch
    {
        Recorrencia.Bimestral => 2,
        Recorrencia.Trimestral => 3,
        Recorrencia.Semestral => 6,
        Recorrencia.Anual => 12,
        _ => 1
    };

    public static string IconeCasa(TipoContaCasa tipo) => tipo switch
    {
        TipoContaCasa.Agua => "gota",
        TipoContaCasa.Energia => "raio",
        TipoContaCasa.Gas => "chama",
        TipoContaCasa.Internet => "wifi",
        TipoContaCasa.Telefone => "telefone",
        TipoContaCasa.Aluguel or TipoContaCasa.Condominio => "casa",
        TipoContaCasa.Streaming => "jornal",
        TipoContaCasa.Mercado => "carrinho",
        TipoContaCasa.Limpeza => "vassoura",
        TipoContaCasa.Escola => "livro",
        TipoContaCasa.Seguro => "cofre",
        TipoContaCasa.Manutencao => "ferramenta",
        _ => "etiqueta"
    };

    /// <summary>Token de cor do design system aplicado ao tipo de conta da casa.</summary>
    public static string CorCasa(TipoContaCasa tipo) => tipo switch
    {
        TipoContaCasa.Agua or TipoContaCasa.Internet or TipoContaCasa.Telefone => "ciano",
        TipoContaCasa.Energia or TipoContaCasa.Gas or TipoContaCasa.Mercado => "ambar",
        TipoContaCasa.Aluguel or TipoContaCasa.Condominio or TipoContaCasa.Seguro => "baixa",
        TipoContaCasa.Escola or TipoContaCasa.Streaming or TipoContaCasa.Limpeza => "roxo",
        _ => "alta"
    };

    /// <summary>Consumo medido com a unidade da conta (ex.: "182 kWh").</summary>
    public static string Consumo(decimal valor, string unidade) =>
        string.IsNullOrWhiteSpace(unidade) ? "—" : Numero(valor, 0) + " " + unidade;
}
