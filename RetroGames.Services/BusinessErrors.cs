using System.Net;

namespace RetroGames.Services;

// Catálogo dos erros de negócio: (Code, DefaultMessage, Status). Códigos a partir de 100.
public static class BusinessErrors
{
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_NAO_ENCONTRADA =
        (100, "Plataforma não encontrada.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_NOME_DUPLICADO =
        (101, "Já existe uma plataforma com este nome.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_POSSUI_JOGOS =
        (102, "Não é possível excluir: existem jogos desta plataforma.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_NAO_ENCONTRADO =
        (103, "Jogo não encontrado.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) CONDICAO_NAO_ENCONTRADA =
        (104, "Condição de jogo não encontrada.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_NAO_ENCONTRADO =
        (105, "Gênero não encontrado.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) EMAIL_JA_CADASTRADO =
        (106, "Já existe uma conta com este e-mail.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_NOME_DUPLICADO =
        (107, "Já existe um gênero com este nome.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_POSSUI_JOGOS =
        (108, "Não é possível excluir: existem jogos com este gênero.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PEDIDO_NAO_ENCONTRADO =
        (109, "Pedido não encontrado.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_INDISPONIVEL =
        (110, "Um ou mais jogos não estão disponíveis para venda.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) ESTOQUE_INSUFICIENTE =
        (111, "Estoque insuficiente.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) SITUACAO_NAO_ENCONTRADA =
        (112, "Situação de pedido não encontrada.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PEDIDO_DE_OUTRO_USUARIO =
        (113, "Você não tem acesso a este pedido.", HttpStatusCode.Forbidden);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PEDIDO_SEM_ITENS =
        (114, "O pedido deve conter ao menos um item.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PEDIDO_QUANTIDADE_INVALIDA =
        (115, "A quantidade deve estar entre 1 e 10.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_PRECO_INVALIDO =
        (116, "O preço deve ser maior que zero.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_ESTOQUE_INVALIDO =
        (117, "O estoque não pode ser negativo.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_ANO_INVALIDO =
        (118, "Ano de lançamento inválido.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) USUARIO_NAO_AUTENTICADO =
        (119, "Faça login para continuar.", HttpStatusCode.Unauthorized);
}
