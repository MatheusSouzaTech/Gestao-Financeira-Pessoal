namespace Gestao_Financeiras.Models;

public enum TipoDespesa
{
    Fixa,
    Variavel,
    Cartao,
    Assinatura,
    Imposto
}

public enum StatusPagamento
{
    Pago,
    Pendente,
    Atrasado
}

public enum FormaPagamento
{
    Debito,
    Credito,
    Pix,
    Boleto,
    Dinheiro
}

public enum TipoConta
{
    ContaCorrente,
    Poupanca,
    Cartao,
    Carteira,
    Investimento
}

public enum Sentimento
{
    Positivo,
    Neutro,
    Negativo
}

/// <summary>Tipo de despesa cadastravel, com cor propria usada nos graficos e badges.</summary>
public sealed class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoDespesa Tipo { get; set; }
    public decimal OrcamentoMensal { get; set; }

    /// <summary>Nome do token de cor do design system (ex.: "alta", "ambar").</summary>
    public string Cor { get; set; } = "ciano";
}

/// <summary>Conta, cartao ou carteira de onde as despesas saem.</summary>
public sealed class Conta
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Instituicao { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }

    /// <summary>Limite total do cartao. Zero para contas que nao possuem limite.</summary>
    public decimal Limite { get; set; }

    public int? DiaFechamento { get; set; }
    public int? DiaVencimento { get; set; }
}

/// <summary>
/// Uma despesa lancada. Parcelamentos sao representados por um lancamento
/// por parcela, o que mantem o calculo mensal direto (sem rateio em tempo de leitura).
/// </summary>
public sealed class Lancamento
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateOnly Vencimento { get; set; }
    public int CategoriaId { get; set; }
    public int ContaId { get; set; }
    public FormaPagamento Forma { get; set; }
    public StatusPagamento Status { get; set; }
    public int Parcela { get; set; } = 1;
    public int TotalParcelas { get; set; } = 1;
    public string Observacao { get; set; } = string.Empty;

    public bool Parcelado => TotalParcelas > 1;
    public string RotuloParcela => Parcelado ? $"{Parcela}/{TotalParcelas}" : "-";
}

/// <summary>Posicao em bolsa exibida no dashboard.</summary>
public sealed class Ativo
{
    public string Ticker { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public decimal VariacaoPct { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoMedio { get; set; }

    public decimal ValorPosicao => Preco * Quantidade;
    public decimal ResultadoValor => (Preco - PrecoMedio) * Quantidade;
    public decimal ResultadoPct => PrecoMedio == 0 ? 0 : (Preco - PrecoMedio) / PrecoMedio * 100;
}

/// <summary>Indice ou cotacao de referencia (Ibovespa, dolar, CDI...).</summary>
public sealed class IndiceMercado
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal VariacaoPct { get; set; }
    public string Formato { get; set; } = "numero";
}

/// <summary>Noticia de mercado vinda de provedor externo.</summary>
public sealed class Noticia
{
    public string Titulo { get; set; } = string.Empty;
    public string Resumo { get; set; } = string.Empty;
    public string Fonte { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public DateTime PublicadoEm { get; set; }
    public string Url { get; set; } = string.Empty;
    public Sentimento Sentimento { get; set; }
    public IReadOnlyList<string> Tickers { get; set; } = [];
    public bool Destaque { get; set; }
}

/// <summary>Fatia do grafico de rosca. Cor e o nome do token do design system.</summary>
public sealed record Fatia(string Rotulo, decimal Valor, string Cor);

/// <summary>Ponto do grafico de evolucao mensal.</summary>
public sealed class ResumoMes
{
    public string Mes { get; set; } = string.Empty;
    public decimal Receitas { get; set; }
    public decimal Despesas { get; set; }

    public decimal Saldo => Receitas - Despesas;
}
