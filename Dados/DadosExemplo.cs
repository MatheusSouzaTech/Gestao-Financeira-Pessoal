using Gestao_Financeiras.Models;

namespace Gestao_Financeiras.Dados;

/// <summary>
/// Massa de dados em memoria usada apenas para visualizar e validar o front-end.
/// As listas sao mutaveis de proposito: as telas incluem/editam itens aqui para que
/// a navegacao entre paginas preserve o que foi digitado durante o teste do design.
/// Quando o back-end entrar, esta classe e descartada por completo.
/// </summary>
public static class DadosExemplo
{
    private static readonly DateOnly Hoje = DateOnly.FromDateTime(DateTime.Today);
    private static int _proximoLancamentoId;
    private static int _proximaCategoriaId;
    private static int _proximaContaCasaId;
    private static int _proximaFaturaCasaId;

    public static List<Categoria> Categorias { get; } =
    [
        new() { Id = 1, Nome = "Moradia", Tipo = TipoDespesa.Fixa, OrcamentoMensal = 3200m, Cor = "ambar" },
        new() { Id = 2, Nome = "Alimentação", Tipo = TipoDespesa.Variavel, OrcamentoMensal = 1800m, Cor = "alta" },
        new() { Id = 3, Nome = "Transporte", Tipo = TipoDespesa.Variavel, OrcamentoMensal = 900m, Cor = "ciano" },
        new() { Id = 4, Nome = "Saúde", Tipo = TipoDespesa.Fixa, OrcamentoMensal = 750m, Cor = "roxo" },
        new() { Id = 5, Nome = "Educação", Tipo = TipoDespesa.Fixa, OrcamentoMensal = 620m, Cor = "ciano" },
        new() { Id = 6, Nome = "Lazer", Tipo = TipoDespesa.Variavel, OrcamentoMensal = 500m, Cor = "roxo" },
        new() { Id = 7, Nome = "Streaming e apps", Tipo = TipoDespesa.Assinatura, OrcamentoMensal = 210m, Cor = "ambar" },
        new() { Id = 8, Nome = "Impostos e taxas", Tipo = TipoDespesa.Imposto, OrcamentoMensal = 480m, Cor = "baixa" }
    ];

    public static List<Conta> Contas { get; } =
    [
        new() { Id = 1, Nome = "Nubank Ultravioleta", Instituicao = "Nu Pagamentos", Tipo = TipoConta.Cartao, Saldo = -4218.90m, Limite = 12000m, DiaFechamento = 28, DiaVencimento = 5 },
        new() { Id = 2, Nome = "Itaú Click", Instituicao = "Itaú Unibanco", Tipo = TipoConta.Cartao, Saldo = -1863.40m, Limite = 7000m, DiaFechamento = 20, DiaVencimento = 28 },
        new() { Id = 3, Nome = "Conta corrente Itaú", Instituicao = "Itaú Unibanco", Tipo = TipoConta.ContaCorrente, Saldo = 9740.15m },
        new() { Id = 4, Nome = "Conta Inter", Instituicao = "Banco Inter", Tipo = TipoConta.ContaCorrente, Saldo = 3125.80m },
        new() { Id = 5, Nome = "Carteira XP", Instituicao = "XP Investimentos", Tipo = TipoConta.Investimento, Saldo = 68430.00m }
    ];

    public static List<Lancamento> Lancamentos { get; } = CriarLancamentos();

    public static List<IndiceMercado> Indices { get; } =
    [
        new() { Nome = "IBOV", Descricao = "Ibovespa", Valor = 137842.19m, VariacaoPct = 0.84m },
        new() { Nome = "USD/BRL", Descricao = "Dólar comercial", Valor = 5.3720m, VariacaoPct = -0.42m, Formato = "moeda4" },
        new() { Nome = "SELIC", Descricao = "Taxa básica a.a.", Valor = 10.50m, VariacaoPct = 0m, Formato = "percentual" },
        new() { Nome = "IFIX", Descricao = "Fundos imobiliários", Valor = 3418.60m, VariacaoPct = 0.19m }
    ];

    public static List<Ativo> Ativos { get; } =
    [
        new() { Ticker = "PETR4", Nome = "Petrobras PN", Preco = 41.28m, VariacaoPct = 1.62m, Quantidade = 300, PrecoMedio = 36.90m },
        new() { Ticker = "VALE3", Nome = "Vale ON", Preco = 58.94m, VariacaoPct = -0.87m, Quantidade = 200, PrecoMedio = 63.10m },
        new() { Ticker = "ITUB4", Nome = "Itaú Unibanco PN", Preco = 34.75m, VariacaoPct = 0.55m, Quantidade = 400, PrecoMedio = 30.20m },
        new() { Ticker = "WEGE3", Nome = "WEG ON", Preco = 52.10m, VariacaoPct = 2.31m, Quantidade = 150, PrecoMedio = 44.80m },
        new() { Ticker = "MXRF11", Nome = "Maxi Renda FII", Preco = 10.42m, VariacaoPct = -0.19m, Quantidade = 1200, PrecoMedio = 10.05m },
        new() { Ticker = "BBAS3", Nome = "Banco do Brasil ON", Preco = 27.63m, VariacaoPct = -1.44m, Quantidade = 250, PrecoMedio = 29.15m }
    ];

    /// <summary>Serie usada no grafico de evolucao; ultimo item e o mes corrente.</summary>
    public static List<ResumoMes> Evolucao { get; } = CriarEvolucao();

    public static List<Noticia> Noticias { get; } = CriarNoticias();

    // Executa depois de todos os inicializadores de campo, garantindo que os
    // contadores continuem de onde a massa de exemplo parou.
    static DadosExemplo()
    {
        _proximaCategoriaId = Categorias.Max(c => c.Id);
        _proximaContaCasaId = ContasCasa.Max(c => c.Id);
    }

    public static int NovoLancamentoId() => ++_proximoLancamentoId;

    public static int NovaCategoriaId() => ++_proximaCategoriaId;

    public static Categoria? BuscarCategoria(int id) => Categorias.FirstOrDefault(c => c.Id == id);

    public static Conta? BuscarConta(int id) => Contas.FirstOrDefault(c => c.Id == id);

    public static string NomeCategoria(int id) => BuscarCategoria(id)?.Nome ?? "—";

    public static string NomeConta(int id) => BuscarConta(id)?.Nome ?? "—";

    public static string CorCategoria(int id) => BuscarCategoria(id)?.Cor ?? "ciano";

    private static List<Lancamento> CriarLancamentos()
    {
        var mesAtual = new DateOnly(Hoje.Year, Hoje.Month, 1);
        var itens = new List<Lancamento>();

        void Add(string descricao, decimal valor, int dia, int mesOffset, int categoriaId, int contaId,
                 FormaPagamento forma, StatusPagamento status, int parcela = 1, int total = 1)
        {
            var referencia = mesAtual.AddMonths(mesOffset);
            var diaValido = Math.Min(dia, DateTime.DaysInMonth(referencia.Year, referencia.Month));
            itens.Add(new Lancamento
            {
                Id = NovoLancamentoId(),
                Descricao = descricao,
                Valor = valor,
                Vencimento = new DateOnly(referencia.Year, referencia.Month, diaValido),
                CategoriaId = categoriaId,
                ContaId = contaId,
                Forma = forma,
                Status = status,
                Parcela = parcela,
                TotalParcelas = total
            });
        }

        // Mes corrente
        Add("Aluguel + condomínio", 2650.00m, 5, 0, 1, 3, FormaPagamento.Boleto, StatusPagamento.Pago);
        Add("Energia elétrica", 318.47m, 12, 0, 1, 3, FormaPagamento.Debito, StatusPagamento.Pago);
        Add("Internet fibra 700MB", 129.90m, 15, 0, 1, 4, FormaPagamento.Debito, StatusPagamento.Pendente);
        Add("Supermercado Assaí", 892.35m, 8, 0, 2, 1, FormaPagamento.Credito, StatusPagamento.Pago);
        Add("Restaurantes e delivery", 476.20m, 18, 0, 2, 1, FormaPagamento.Credito, StatusPagamento.Pendente);
        Add("Combustível", 540.00m, 10, 0, 3, 2, FormaPagamento.Credito, StatusPagamento.Pago);
        Add("Seguro do carro", 289.90m, 20, 0, 3, 3, FormaPagamento.Debito, StatusPagamento.Pendente, 7, 12);
        Add("Plano de saúde", 684.30m, 7, 0, 4, 3, FormaPagamento.Debito, StatusPagamento.Pago);
        Add("Faculdade", 620.00m, 10, 0, 5, 4, FormaPagamento.Boleto, StatusPagamento.Atrasado);
        Add("Notebook Dell", 458.25m, 5, 0, 6, 1, FormaPagamento.Credito, StatusPagamento.Pendente, 4, 10);
        Add("Netflix + Spotify + iCloud", 94.80m, 14, 0, 7, 2, FormaPagamento.Credito, StatusPagamento.Pago);
        Add("Academia", 149.90m, 6, 0, 6, 2, FormaPagamento.Credito, StatusPagamento.Pago);
        Add("IPTU", 187.40m, 25, 0, 8, 3, FormaPagamento.Boleto, StatusPagamento.Pendente, 5, 10);
        Add("Viagem — passagens", 612.70m, 22, 0, 6, 1, FormaPagamento.Credito, StatusPagamento.Pendente, 2, 6);

        // Mes seguinte (parcelas futuras ja programadas)
        Add("Notebook Dell", 458.25m, 5, 1, 6, 1, FormaPagamento.Credito, StatusPagamento.Pendente, 5, 10);
        Add("Seguro do carro", 289.90m, 20, 1, 3, 3, FormaPagamento.Debito, StatusPagamento.Pendente, 8, 12);
        Add("Viagem — passagens", 612.70m, 22, 1, 6, 1, FormaPagamento.Credito, StatusPagamento.Pendente, 3, 6);
        Add("IPTU", 187.40m, 25, 1, 8, 3, FormaPagamento.Boleto, StatusPagamento.Pendente, 6, 10);

        // Mes anterior (historico)
        Add("Aluguel + condomínio", 2650.00m, 5, -1, 1, 3, FormaPagamento.Boleto, StatusPagamento.Pago);
        Add("Supermercado", 1043.90m, 8, -1, 2, 1, FormaPagamento.Credito, StatusPagamento.Pago);
        Add("Manutenção do carro", 780.00m, 16, -1, 3, 2, FormaPagamento.Credito, StatusPagamento.Pago);
        Add("Plano de saúde", 684.30m, 7, -1, 4, 3, FormaPagamento.Debito, StatusPagamento.Pago);

        return itens;
    }

    private static List<ResumoMes> CriarEvolucao()
    {
        decimal[] receitas = [12400, 12400, 13850, 12400, 12400, 14200];
        decimal[] despesas = [8920, 10430, 9180, 11240, 9860, 10520];

        return Enumerable.Range(0, receitas.Length)
            .Select(i => new ResumoMes
            {
                Mes = Formato.MesAno(Hoje.AddMonths(i - receitas.Length + 1)),
                Receitas = receitas[i],
                Despesas = despesas[i]
            })
            .ToList();
    }

    private static List<Noticia> CriarNoticias()
    {
        var agora = DateTime.Now;
        return
        [
            new()
            {
                Titulo = "Ibovespa renova máxima histórica puxado por bancos e commodities",
                Resumo = "O índice fechou aos 137.842 pontos, com giro financeiro 18% acima da média das últimas vinte sessões. Investidor estrangeiro voltou a ser comprador líquido na B3.",
                Fonte = "InfoMoney", Categoria = "Bolsa", PublicadoEm = agora.AddMinutes(-12),
                Url = "#", Sentimento = Sentimento.Positivo, Tickers = ["IBOV", "ITUB4", "BBAS3"], Destaque = true
            },
            new()
            {
                Titulo = "Copom sinaliza manutenção da Selic em 10,50% na próxima reunião",
                Resumo = "Ata reforça cautela com o cenário fiscal e com a desancoragem das expectativas de inflação para 2026, apesar da desaceleração do IPCA de serviços.",
                Fonte = "Valor Econômico", Categoria = "Macroeconomia", PublicadoEm = agora.AddMinutes(-47),
                Url = "#", Sentimento = Sentimento.Neutro, Tickers = ["SELIC"], Destaque = true
            },
            new()
            {
                Titulo = "Petrobras aprova dividendos extraordinários de R$ 1,20 por ação",
                Resumo = "Pagamento será feito em duas parcelas, com data-com no fim do mês. Conselho manteve o plano de investimentos de médio prazo sem alterações.",
                Fonte = "Reuters", Categoria = "Empresas", PublicadoEm = agora.AddHours(-2),
                Url = "#", Sentimento = Sentimento.Positivo, Tickers = ["PETR4", "PETR3"]
            },
            new()
            {
                Titulo = "Dólar recua a R$ 5,37 com fluxo estrangeiro e commodities em alta",
                Resumo = "Moeda americana perde força frente a divisas emergentes após dados de emprego mais fracos nos Estados Unidos reduzirem a aposta em juros altos por mais tempo.",
                Fonte = "Bloomberg Línea", Categoria = "Câmbio", PublicadoEm = agora.AddHours(-3),
                Url = "#", Sentimento = Sentimento.Positivo, Tickers = ["USD/BRL"]
            },
            new()
            {
                Titulo = "Vale reduz projeção de produção de minério de ferro para o ano",
                Resumo = "Companhia revisou o guidance após paradas não programadas no sistema Norte. Analistas veem impacto limitado no fluxo de caixa do próximo trimestre.",
                Fonte = "Exame", Categoria = "Empresas", PublicadoEm = agora.AddHours(-5),
                Url = "#", Sentimento = Sentimento.Negativo, Tickers = ["VALE3"]
            },
            new()
            {
                Titulo = "IFIX sobe pela quarta sessão seguida com queda dos juros longos",
                Resumo = "Fundos de papel lideram os ganhos, mas gestores alertam para a compressão dos spreads em relação ao IPCA+ dos títulos públicos.",
                Fonte = "Suno Notícias", Categoria = "Fundos imobiliários", PublicadoEm = agora.AddHours(-7),
                Url = "#", Sentimento = Sentimento.Positivo, Tickers = ["IFIX", "MXRF11"]
            },
            new()
            {
                Titulo = "Inflação de serviços desacelera e reforça aposta em corte de juros no 2º semestre",
                Resumo = "IPCA-15 veio abaixo do consenso, com difusão em queda. Curva de juros futuros já embute dois cortes de 0,25 ponto percentual até dezembro.",
                Fonte = "CNN Brasil Business", Categoria = "Macroeconomia", PublicadoEm = agora.AddHours(-9),
                Url = "#", Sentimento = Sentimento.Positivo, Tickers = ["IPCA"]
            },
            new()
            {
                Titulo = "WEG anuncia expansão de fábrica no México com investimento de US$ 90 milhões",
                Resumo = "Unidade deve entrar em operação no fim do próximo ano e focar em motores industriais para o mercado norte-americano.",
                Fonte = "InfoMoney", Categoria = "Empresas", PublicadoEm = agora.AddHours(-11),
                Url = "#", Sentimento = Sentimento.Positivo, Tickers = ["WEGE3"]
            },
            new()
            {
                Titulo = "Bitcoin perde suporte dos US$ 60 mil em dia de realização nas criptos",
                Resumo = "Saída líquida dos ETFs à vista soma US$ 320 milhões na semana, o maior volume desde a última correção do mercado.",
                Fonte = "CoinTelegraph Brasil", Categoria = "Cripto", PublicadoEm = agora.AddHours(-14),
                Url = "#", Sentimento = Sentimento.Negativo, Tickers = ["BTC"]
            },
            new()
            {
                Titulo = "Varejo restrito cresce 0,4% em abril e supera expectativas do mercado",
                Resumo = "Alta foi puxada por hipermercados e artigos farmacêuticos, enquanto móveis e eletrodomésticos seguiram pressionados pelo crédito caro.",
                Fonte = "Agência Brasil", Categoria = "Macroeconomia", PublicadoEm = agora.AddHours(-19),
                Url = "#", Sentimento = Sentimento.Neutro, Tickers = []
            }
        ];
    }

    // ----- Contas da casa -------------------------------------------------

    public static List<Morador> Moradores { get; } =
    [
        new() { Id = 1, Nome = "Matheus", Papel = "Titular", RendaMensal = 8200m, CotaRateioPct = 55m, Cor = "ciano" },
        new() { Id = 2, Nome = "Camila", Papel = "Cônjuge", RendaMensal = 6400m, CotaRateioPct = 40m, Cor = "roxo" },
        new() { Id = 3, Nome = "Lucas", Papel = "Dependente", RendaMensal = 0m, CotaRateioPct = 5m, Cor = "ambar" }
    ];

    public static List<ContaCasa> ContasCasa { get; } =
    [
        new() { Id = 1, Nome = "Aluguel do apartamento", Tipo = TipoContaCasa.Aluguel, Fornecedor = "Imobiliária Lar Certo", NumeroInstalacao = "CT-88421", ValorPrevisto = 2100m, DiaVencimento = 5, ContaId = 3, Forma = FormaPagamento.Boleto, ResponsavelId = 1, Essencial = true },
        new() { Id = 2, Nome = "Condomínio", Tipo = TipoContaCasa.Condominio, Fornecedor = "Ed. Villa Nova", NumeroInstalacao = "AP 74", ValorPrevisto = 550m, DiaVencimento = 5, ContaId = 3, Forma = FormaPagamento.Boleto, ResponsavelId = 1, Essencial = true },
        new() { Id = 3, Nome = "Energia elétrica", Tipo = TipoContaCasa.Energia, Fornecedor = "Enel", NumeroInstalacao = "3004119872", ValorPrevisto = 320m, DiaVencimento = 12, ContaId = 3, Forma = FormaPagamento.Debito, DebitoAutomatico = true, ResponsavelId = 1, UnidadeConsumo = "kWh", Essencial = true },
        new() { Id = 4, Nome = "Água e esgoto", Tipo = TipoContaCasa.Agua, Fornecedor = "Sabesp", NumeroInstalacao = "0071554-2", ValorPrevisto = 138m, DiaVencimento = 18, ContaId = 3, Forma = FormaPagamento.Debito, DebitoAutomatico = true, ResponsavelId = 2, UnidadeConsumo = "m³", Essencial = true },
        new() { Id = 5, Nome = "Gás encanado", Tipo = TipoContaCasa.Gas, Fornecedor = "Comgás", NumeroInstalacao = "994120033", ValorPrevisto = 96m, DiaVencimento = 22, ContaId = 4, Forma = FormaPagamento.Boleto, ResponsavelId = 2, UnidadeConsumo = "m³", Essencial = true },
        new() { Id = 6, Nome = "Internet fibra 700MB", Tipo = TipoContaCasa.Internet, Fornecedor = "Vivo Fibra", NumeroInstalacao = "VF-2298-01", ValorPrevisto = 129.90m, DiaVencimento = 15, ContaId = 4, Forma = FormaPagamento.Debito, DebitoAutomatico = true, ResponsavelId = 1, Essencial = true },
        new() { Id = 7, Nome = "Celulares (3 linhas)", Tipo = TipoContaCasa.Telefone, Fornecedor = "Claro", NumeroInstalacao = "Conta 55.221", ValorPrevisto = 179.70m, DiaVencimento = 10, ContaId = 1, Forma = FormaPagamento.Credito, ResponsavelId = 1, UnidadeConsumo = "GB", Essencial = false },
        new() { Id = 8, Nome = "Streaming (Netflix, Spotify, iCloud)", Tipo = TipoContaCasa.Streaming, Fornecedor = "Diversos", ValorPrevisto = 94.80m, DiaVencimento = 14, ContaId = 2, Forma = FormaPagamento.Credito, ResponsavelId = 2, Essencial = false },
        new() { Id = 9, Nome = "Mercado do mês", Tipo = TipoContaCasa.Mercado, Fornecedor = "Assaí / hortifruti", ValorPrevisto = 1150m, DiaVencimento = 8, ContaId = 1, Forma = FormaPagamento.Credito, ResponsavelId = 2, Essencial = true },
        new() { Id = 10, Nome = "Diarista (2x por semana)", Tipo = TipoContaCasa.Limpeza, Fornecedor = "Rosana", ValorPrevisto = 640m, DiaVencimento = 28, ContaId = 3, Forma = FormaPagamento.Pix, ResponsavelId = 2, Essencial = false },
        new() { Id = 11, Nome = "Escola do Lucas", Tipo = TipoContaCasa.Escola, Fornecedor = "Colégio Horizonte", NumeroInstalacao = "MAT-2026-338", ValorPrevisto = 980m, DiaVencimento = 10, ContaId = 3, Forma = FormaPagamento.Boleto, ResponsavelId = 1, Essencial = true },
        new() { Id = 12, Nome = "Seguro residencial", Tipo = TipoContaCasa.Seguro, Fornecedor = "Porto Seguro", NumeroInstalacao = "AP-771244", ValorPrevisto = 468m, DiaVencimento = 20, ContaId = 3, Forma = FormaPagamento.Boleto, Recorrencia = Recorrencia.Anual, ResponsavelId = 1, Essencial = false },
        new() { Id = 13, Nome = "IPTU", Tipo = TipoContaCasa.Manutencao, Fornecedor = "Prefeitura", NumeroInstalacao = "IPTU 118.442-0", ValorPrevisto = 187.40m, DiaVencimento = 25, ContaId = 3, Forma = FormaPagamento.Boleto, ResponsavelId = 1, Essencial = true, Observacao = "Parcelado em 10x" }
    ];

    public static List<FaturaCasa> FaturasCasa { get; } = CriarFaturasCasa();

    public static int NovaContaCasaId() => ++_proximaContaCasaId;

    public static int NovaFaturaCasaId() => ++_proximaFaturaCasaId;

    public static ContaCasa? BuscarContaCasa(int id) => ContasCasa.FirstOrDefault(c => c.Id == id);

    public static Morador? BuscarMorador(int id) => Moradores.FirstOrDefault(m => m.Id == id);

    public static string NomeMorador(int id) => BuscarMorador(id)?.Nome ?? "—";

    public static string CorMorador(int id) => BuscarMorador(id)?.Cor ?? "ciano";

    /// <summary>Primeiro dia do mes, usado como competencia das faturas da casa.</summary>
    public static DateOnly CompetenciaAtual => new(Hoje.Year, Hoje.Month, 1);

    /// <summary>Vencimento da conta no mes informado, respeitando meses mais curtos.</summary>
    public static DateOnly VencimentoNoMes(ContaCasa conta, DateOnly competencia)
    {
        var dia = Math.Clamp(conta.DiaVencimento, 1, DateTime.DaysInMonth(competencia.Year, competencia.Month));
        return new DateOnly(competencia.Year, competencia.Month, dia);
    }

    private static List<FaturaCasa> CriarFaturasCasa()
    {
        var mesAtual = new DateOnly(Hoje.Year, Hoje.Month, 1);
        var faturas = new List<FaturaCasa>();

        // Variacao deterministica por conta/mes: evita numeros identicos em todas as
        // competencias sem depender de Random (o resultado precisa ser estavel na tela).
        static decimal Fator(int contaId, int mesOffset) =>
            1m + ((contaId * 7 + mesOffset * 13) % 17 - 8) / 100m;

        foreach (var conta in ContasCasa.Where(c => c.Ativa))
        {
            var passo = Formato.MesesEntreCobrancas(conta.Recorrencia);

            for (var offset = -3; offset <= 0; offset++)
            {
                if (offset % passo != 0)
                {
                    continue;
                }

                var competencia = mesAtual.AddMonths(offset);
                var vencimento = VencimentoNoMes(conta, competencia);
                var valor = Math.Round(conta.ValorPrevisto * Fator(conta.Id, offset), 2);

                var status = offset < 0 ? StatusPagamento.Pago
                    : vencimento < Hoje ? StatusPagamento.Atrasado
                    : StatusPagamento.Pendente;

                // Duas contas do mes corrente ja quitadas, para a tela mostrar os tres estados.
                if (offset == 0 && conta.DebitoAutomatico)
                {
                    status = StatusPagamento.Pago;
                }

                faturas.Add(new FaturaCasa
                {
                    Id = ++_proximaFaturaCasaId,
                    ContaCasaId = conta.Id,
                    Competencia = competencia,
                    Valor = valor,
                    Consumo = conta.TemMedicao ? Math.Round(valor / 1.8m, 0) : 0m,
                    Vencimento = vencimento,
                    Status = status,
                    PagoEm = status == StatusPagamento.Pago ? vencimento : null
                });
            }
        }

        return faturas;
    }
}
