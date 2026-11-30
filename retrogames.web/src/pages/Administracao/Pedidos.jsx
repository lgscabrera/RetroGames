import { useEffect, useState } from 'react'
import { pedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco } from '../../utils/formatar'
import { Carregando, EstadoVazio, MensagemErro } from '../../components/MensagensEstado'

export default function PedidosAdministracao() {
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')

  const carregar = () => {
    setCarregando(true)
    setErro('')
    pedidoApi.todos()
      .then(setPedidos)
      .catch((falha) => setErro(obterMensagemErro(falha)))
      .finally(() => setCarregando(false))
  }

  useEffect(() => {
    let cancelado = false
    pedidoApi.todos()
      .then((resultado) => {
        if (!cancelado) setPedidos(resultado)
      })
      .catch((falha) => {
        if (!cancelado) setErro(obterMensagemErro(falha))
      })
      .finally(() => {
        if (!cancelado) setCarregando(false)
      })

    return () => {
      cancelado = true
    }
  }, [])

  return (
    <div>
      <h1 className="h3 mb-3">Pedidos dos clientes</h1>
      {carregando && <Carregando texto="Carregando pedidos..." />}
      <MensagemErro mensagem={erro} aoTentarNovamente={carregar} />
      {!carregando && !erro && pedidos.length === 0 &&
        <EstadoVazio titulo="Nenhum pedido registrado." />}

      {!carregando && !erro && pedidos.map((pedido) => (
        <section key={pedido.id} className="card mb-3">
          <div className="card-body">
            <div className="d-flex justify-content-between align-items-start mb-3">
              <div>
                <h2 className="h6 mb-1">Pedido #{pedido.id}</h2>
                <div>{pedido.nomeUsuario}</div>
                <div className="text-muted small">{pedido.emailUsuario}</div>
                <div className="text-muted small">
                  {new Date(pedido.data).toLocaleString('pt-BR')}
                </div>
              </div>
              <span className="badge text-bg-secondary">{pedido.situacao}</span>
            </div>

            <div className="table-responsive">
              <table className="table table-sm align-middle mb-2">
                <thead>
                  <tr>
                    <th>Jogo</th>
                    <th>Quantidade</th>
                    <th>Preço unitário</th>
                    <th>Subtotal</th>
                  </tr>
                </thead>
                <tbody>
                  {pedido.itens.map((item) => (
                    <tr key={item.idJogo}>
                      <td>{item.nomeJogo}</td>
                      <td>{item.quantidade}</td>
                      <td>{formatarPreco(item.precoUnitario)}</td>
                      <td>{formatarPreco(item.precoUnitario * item.quantidade)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <strong>Total: {formatarPreco(pedido.total)}</strong>
          </div>
        </section>
      ))}
    </div>
  )
}
