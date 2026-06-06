using GicoClinical.Aplicacao.DTOs;
using GicoClinical.Dominio.Entidades;
using GicoClinical.Dominio.Enumeradores;
using GicoClinical.Dominio.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace GicoClinical.Servicos;

public class BurnoutServico
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly IEscalaRepositorio _escalaRepositorio;
    private readonly ITecnicoRepositorio _tecnicoRepositorio;
    private readonly IUsuarioRepositorio _usuarioRepositorio;

    public BurnoutServico(
        HttpClient httpClient,
        IConfiguration configuration,
        IEscalaRepositorio escalaRepositorio,
        ITecnicoRepositorio tecnicoRepositorio,
        IUsuarioRepositorio usuarioRepositorio)
    {
        _httpClient = httpClient;
        _apiKey = configuration["GitHub:Token"]!;
        _escalaRepositorio = escalaRepositorio;
        _tecnicoRepositorio = tecnicoRepositorio;
        _usuarioRepositorio = usuarioRepositorio;
    }

    public async Task<RespostaBurnoutDto> EnviarMensagemAsync(MensagemBurnoutDto dto)
    {
        var mensagemLower = dto.Mensagem.ToLower();

        var isPedidoCadastro = mensagemLower.Contains("cadastrar") ||
                               mensagemLower.Contains("cadastre") ||
                               mensagemLower.Contains("adicionar técnico") ||
                               mensagemLower.Contains("adicione") ||
                               mensagemLower.Contains("novo técnico") ||
                               mensagemLower.Contains("criar técnico") ||
                               mensagemLower.Contains("crie um técnico") ||
                               mensagemLower.Contains("registrar técnico");

        var isPedidoRelatorio = mensagemLower.Contains("relatório") ||
                                mensagemLower.Contains("relatorio") ||
                                mensagemLower.Contains("risco") ||
                                mensagemLower.Contains("escalados") ||
                                mensagemLower.Contains("gere um") ||
                                mensagemLower.Contains("gerar");

        if (isPedidoCadastro && dto.Perfil == "EnfermeiroChefe")
            return await CadastrarTecnicoAsync(dto.Mensagem);

        if (isPedidoRelatorio && dto.Perfil == "EnfermeiroChefe")
            return await GerarRelatorioAsync();

        return await ResponderPerguntaAsync(dto.Mensagem);
    }

    private async Task<RespostaBurnoutDto> CadastrarTecnicoAsync(string mensagem)
    {
        var nomeExtraido = await ChamarIAAsync(
            systemPrompt: @"Você é um assistente que extrai nomes de mensagens.
                Extraia APENAS o nome completo da pessoa mencionada na mensagem.
                Responda SOMENTE com o nome, sem pontuação, sem explicações, sem texto adicional.
                Exemplo: se a mensagem for 'cadastre o técnico João Silva', responda apenas 'João Silva'.",
            userPrompt: mensagem,
            maxTokens: 50);

        var nome = nomeExtraido.Trim();

        if (string.IsNullOrWhiteSpace(nome) || nome.Length < 2)
        {
            return new RespostaBurnoutDto
            {
                Resposta = "Não consegui identificar o nome do técnico. Por favor, informe o nome completo. Exemplo: 'Cadastre o técnico João Silva'."
            };
        }

        var primeiroNome = nome.Split(' ')[0].ToLower();
        primeiroNome = RemoverAcentos(primeiroNome);
        var email = $"{primeiroNome}@hospital.com";

        var usuarioExistente = await _usuarioRepositorio.ObterPorEmailAsync(email);
        if (usuarioExistente != null)
        {
            return new RespostaBurnoutDto
            {
                Resposta = $"Já existe um técnico com o email {email}. Por favor, verifique ou informe um nome diferente."
            };
        }

        var usuario = new Usuario
        {
            Nome = nome,
            Email = email,
            SenhaHash = "senha123",
            Perfil = PerfilUsuario.TecnicoEnfermagem,
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };

        await _usuarioRepositorio.AdicionarAsync(usuario);

        var tecnico = new TecnicoEnfermagem
        {
            UsuarioId = usuario.Id
        };

        await _tecnicoRepositorio.AdicionarAsync(tecnico);

        return new RespostaBurnoutDto
        {
            Resposta = $"Técnico cadastrado com sucesso!\n\n" +
                       $"Nome: {nome}\n" +
                       $"Email: {email}\n" +
                       $"Senha padrão: senha123\n\n" +
                       $"O técnico já pode acessar o sistema com essas credenciais."
        };
    }

    private string RemoverAcentos(string texto)
    {
        var acentos = new Dictionary<char, char>
        {
            {'á','a'}, {'à','a'}, {'â','a'}, {'ã','a'}, {'ä','a'},
            {'é','e'}, {'è','e'}, {'ê','e'}, {'ë','e'},
            {'í','i'}, {'ì','i'}, {'î','i'}, {'ï','i'},
            {'ó','o'}, {'ò','o'}, {'ô','o'}, {'õ','o'}, {'ö','o'},
            {'ú','u'}, {'ù','u'}, {'û','u'}, {'ü','u'},
            {'ç','c'}, {'ñ','n'}
        };

        var resultado = new StringBuilder();
        foreach (var c in texto)
        {
            resultado.Append(acentos.TryGetValue(c, out var substituto) ? substituto : c);
        }
        return resultado.ToString();
    }

    private async Task<RespostaBurnoutDto> GerarRelatorioAsync()
    {
        var hoje = DateTime.Today;
        var dataInicio = hoje.AddDays(-7);
        var dataFim = hoje.AddDays(1);

        var escalas = await _escalaRepositorio.ObterEscalasPorPeriodoAsync(dataInicio, dataFim);

        var tecnicoGrupos = escalas
            .GroupBy(e => e.TecnicoEnfermagemId)
            .Select(g => new
            {
                Nome = g.First().TecnicoEnfermagem?.Usuario?.Nome ?? "Técnico não identificado",
                Datas = g.Select(e => e.Data.Date).OrderBy(d => d).ToList()
            })
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine($"Data do relatório: {hoje:dd/MM/yyyy}");
        sb.AppendLine($"Período analisado: {dataInicio:dd/MM/yyyy} até {hoje:dd/MM/yyyy}");
        sb.AppendLine();

        var tecnicosEmRisco = new List<object>();
        var tecnicosSemRisco = new List<object>();

        foreach (var tecnico in tecnicoGrupos)
        {
            var datasDistintas = tecnico.Datas.Distinct().OrderBy(d => d).ToList();
            var diasConsecutivos = new List<string>();

            for (int i = 0; i < datasDistintas.Count - 1; i++)
            {
                var diferenca = (datasDistintas[i + 1] - datasDistintas[i]).Days;
                if (diferenca == 1)
                    diasConsecutivos.Add($"{datasDistintas[i]:dd/MM} e {datasDistintas[i + 1]:dd/MM}");
            }

            var diasDuplicados = tecnico.Datas
                .GroupBy(d => d)
                .Where(g => g.Count() >= 2)
                .Select(g => $"{g.Key:dd/MM} ({g.Count()} escalas)")
                .ToList();

            var emRisco = diasConsecutivos.Any() || diasDuplicados.Any();

            if (emRisco)
                tecnicosEmRisco.Add(new { tecnico.Nome, diasConsecutivos, diasDuplicados, TotalEscalas = tecnico.Datas.Count });
            else
                tecnicosSemRisco.Add(new { tecnico.Nome, TotalEscalas = tecnico.Datas.Count });
        }

        if (!tecnicosEmRisco.Any())
            sb.AppendLine("Nenhum técnico identificado em situação de risco no período analisado.");
        else
        {
            sb.AppendLine($"TÉCNICOS EM RISCO ({tecnicosEmRisco.Count}):");
            foreach (dynamic t in tecnicosEmRisco)
            {
                sb.AppendLine($"- {t.Nome}:");
                sb.AppendLine($"  Total de escalas no período: {t.TotalEscalas}");
                if (t.diasConsecutivos.Count > 0)
                    sb.AppendLine($"  Dias consecutivos sem descanso: {string.Join(", ", t.diasConsecutivos)}");
                if (t.diasDuplicados.Count > 0)
                    sb.AppendLine($"  Dias com dupla escala: {string.Join(", ", t.diasDuplicados)}");
            }
        }

        sb.AppendLine();
        if (tecnicosSemRisco.Any())
        {
            sb.AppendLine($"TÉCNICOS SEM RISCO ({tecnicosSemRisco.Count}):");
            foreach (dynamic t in tecnicosSemRisco)
                sb.AppendLine($"- {t.Nome}: {t.TotalEscalas} escala(s) no período, com descanso adequado.");
        }

        var resposta = await ChamarIAAsync(
            systemPrompt: @"Você é um especialista em saúde mental para equipes de enfermagem.
                Gere relatórios formais e detalhados sobre riscos de burnout em português.
                Seja empático, profissional e baseie-se em evidências científicas.",
            userPrompt: $@"Gere um relatório detalhado e individualizado sobre riscos de saúde mental 
                com base nos dados abaixo:

                {sb}

                Contexto importante: 
                - Cada bloco representa um turno de trabalho completo.
                - Técnicos escalados em dias consecutivos sem pelo menos um dia de descanso estão em risco.
                - Técnicos escalados duas vezes no mesmo dia também estão em risco.

                Por favor, gere um relatório completo incluindo:
                1. Resumo geral da situação do período analisado
                2. Análise individualizada de CADA técnico em risco com nível de urgência
                3. Análise dos técnicos sem risco
                4. Impactos potenciais na saúde mental e qualidade do atendimento
                5. Recomendações específicas para o enfermeiro chefe para cada técnico em risco
                6. Ações urgentes necessárias",
            maxTokens: 3000);

        return new RespostaBurnoutDto { Resposta = resposta };
    }

    private async Task<RespostaBurnoutDto> ResponderPerguntaAsync(string mensagem)
    {
        var resposta = await ChamarIAAsync(
            systemPrompt: @"Você é um assistente especializado em saúde mental 
                voltado exclusivamente para equipes de enfermagem hospitalar.
                REGRAS:
                - Responda APENAS perguntas relacionadas a burnout, estresse, 
                  saúde mental e bem-estar de profissionais de enfermagem.
                - Se a pergunta não for sobre esses temas, responda educadamente 
                  que você só pode ajudar com questões relacionadas ao burnout.
                - Responda sempre em português.
                - Seja empático e prático.
                - Baseie suas respostas em evidências científicas.",
            userPrompt: mensagem,
            maxTokens: 500);

        return new RespostaBurnoutDto { Resposta = resposta };
    }

    private async Task<string> ChamarIAAsync(string systemPrompt, string userPrompt, int maxTokens)
    {
        var payload = new
        {
            model = "gpt-4.1",
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
            },
            max_tokens = maxTokens
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

        var response = await _httpClient.PostAsync(
            "https://models.inference.ai.azure.com/chat/completions", content);

        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return $"Erro: {responseJson}";

        using var doc = JsonDocument.Parse(responseJson);
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "Não foi possível obter uma resposta.";
    }
}