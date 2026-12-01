import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { jogoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../utils/formatar'
import { obterLogoDoJogo } from '../../utils/logosJogos'
import { Carregando, MensagemErro, EstadoVazio } from '../../components/MensagensEstado'
import { useCarrinho } from '../../hooks/useCarrinho'

const nomeDoGenero = (genero) => (typeof genero === 'string' ? genero : genero.nome)

export default function DetalheJogo() {
  const { id } = useParams()
  const [jogo, setJogo] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [idCarregado, setIdCarregado] = useState(null)
  const [naoEncontrado, setNaoEncontrado] = useState(false)
  const [erro, setErro] = useState('')
  const { adicionar, quantidadeTotal } = useCarrinho()

  const obterJogo = useCallback(() => jogoApi.buscarPorId(id), [id])

  const carregarJogo = useCallback(() => {
    setCarregando(true)
    setErro('')
    setNaoEncontrado(false)
    obterJogo()
      .then(setJogo)
      .catch((falha) => {
        if (falha?.response?.status === 404) {
          setJogo(null)
          setNaoEncontrado(true)
        }
        else setErro(obterMensagemErro(falha))
      })
      .finally(() => {
        setIdCarregado(id)
        setCarregando(false)
      })
  }, [id, obterJogo])

  useEffect(() => {
    let cancelado = false
    obterJogo()
      .then((dados) => {
        if (cancelado) return
        setJogo(dados)
        setNaoEncontrado(false)
        setErro('')
      })
      .catch((falha) => {
        if (cancelado) return
        if (falha?.response?.status === 404) {
          setJogo(null)
          setNaoEncontrado(true)
        } else {
          setJogo(null)
          setErro(obterMensagemErro(falha))
        }
      })
      .finally(() => {
        if (!cancelado) {
          setIdCarregado(id)
          setCarregando(false)
        }
      })

    return () => {
      cancelado = true
    }
  }, [id, obterJogo])

  const exibindoCarregamento = carregando || idCarregado !== id
  const logo = jogo ? obterLogoDoJogo(jogo.nome) : null

  return (
    <div>
      <Link to="/" className="d-inline-block mb-3">← Voltar ao catálogo</Link>

      {exibindoCarregamento && <Carregando texto="Carregando jogo..." />}
      <MensagemErro mensagem={erro} aoTentarNovamente={carregarJogo} />

      {!exibindoCarregamento && naoEncontrado && <EstadoVazio titulo="Jogo não encontrado." />}

      {!exibindoCarregamento && jogo && (
        <article>
          {logo && (
            <img
              className="logo-jogo-detalhe"
              src={logo}
              alt={`Logo de ${jogo.nome}`}
            />
          )}
          <h1 className="h3">{jogo.nome}</h1>
          <p className="text-muted">
            {jogo.nomePlataforma} · {jogo.anoLancamento}
            {jogo.descricaoCondicao ? ` · ${jogo.descricaoCondicao}` : ''}
          </p>
          <p>{jogo.descricao || 'Sem descrição.'}</p>
          {jogo.generos?.length > 0 && (
            <p className="small">Gêneros: {jogo.generos.map(nomeDoGenero).join(', ')}</p>
          )}
          <p className="h4">{formatarPreco(jogo.preco)}</p>
          {jogo.estoque === 0 || !jogo.ativo
            ? <span className="badge text-bg-secondary">Esgotado</span>
            : (
              <div className="d-flex align-items-center gap-3">
                <span className="small text-muted">{jogo.estoque} em estoque</span>
                <button type="button" className="btn btn-primary"
                  onClick={() => adicionar(jogo)}>Adicionar ao carrinho</button>
                {quantidadeTotal > 0 && (
                  <Link className="btn btn-outline-secondary" to="/carrinho">Ver carrinho</Link>
                )}
              </div>
            )}
        </article>
      )}
    </div>
  )
}
