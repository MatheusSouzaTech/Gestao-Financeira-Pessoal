namespace Gestao_Financeiras.Models;

/// <summary>Natureza da despesa domestica. Define icone, cor e unidade de consumo padrao.</summary>
public enum TipoContaCasa
{
    Agua,
    Energia,
    Gas,
    Internet,
    Telefone,
    Aluguel,
    Condominio,
    Streaming,
    Mercado,
    Limpeza,
    Escola,
    Seguro,
    Manutencao,
    Outros
}

/// <summary>Periodicidade da conta da casa; define o proximo vencimento previsto.</summary>
public enum Recorrencia
{
    Mensal,
    Bimestral,
    Trimestral,
    Semestral,
    Anual,
    Avulsa
}

/// <summary>Pessoa da casa que responde por contas e participa do rateio.</summary>
public sealed class Morador
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Papel { get; set; } = string.Empty;
    public decimal RendaMensal { get; set; }

    /// <summary>Cota do custo da casa atribuida a este morador, em percentual.</summary>
    public decimal CotaRateioPct { get; set; }

    public string Cor { get; set; } = "ciano";
}

/// <summary>
/// Conta recorrente da casa (agua, luz, aluguel, escola...). Diferente de
/// <see cref="Lancamento"/>, guarda os dados do contrato: fornecedor, instalacao,
/// responsavel, consumo medido e se o debito e automatico.
/// </summary>
public sealed class ContaCasa
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public TipoContaCasa Tipo { get; set; }
    public string Fornecedor { get; set; } = string.Empty;

    /// <summary>Numero de instalacao, matricula ou codigo de cliente na concessionaria.</summary>
    public string NumeroInstalacao { get; set; } = string.Empty;

    public decimal ValorPrevisto { get; set; }
    public int DiaVencimento { get; set; } = 10;
    public Recorrencia Recorrencia { get; set; } = Recorrencia.Mensal;

    /// <summary>Conta bancaria ou cartao de onde a despesa sai.</summary>
    public int ContaId { get; set; }

    public FormaPagamento Forma { get; set; } = FormaPagamento.Boleto;
    public bool DebitoAutomatico { get; set; }

    /// <summary>Conta essencial nao entra em corte de gastos; usada nos indicadores.</summary>
    public bool Essencial { get; set; } = true;

    public int ResponsavelId { get; set; }

    /// <summary>Unidade do consumo medido (kWh, m3, GB). Vazio quando nao ha medicao.</summary>
    public string UnidadeConsumo { get; set; } = string.Empty;

    public string Observacao { get; set; } = string.Empty;
    public bool Ativa { get; set; } = true;

    public bool TemMedicao => !string.IsNullOrWhiteSpace(UnidadeConsumo);
}

/// <summary>Fatura de um mes de uma conta da casa (previsto x realizado).</summary>
public sealed class FaturaCasa
{
    public int Id { get; set; }
    public int ContaCasaId { get; set; }

    /// <summary>Mes de referencia; sempre o dia 1 para simplificar as comparacoes.</summary>
    public DateOnly Competencia { get; set; }

    public decimal Valor { get; set; }

    /// <summary>Leitura do medidor no periodo, na unidade da conta.</summary>
    public decimal Consumo { get; set; }

    public DateOnly Vencimento { get; set; }
    public StatusPagamento Status { get; set; }
    public DateOnly? PagoEm { get; set; }
}
