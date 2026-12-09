
import api from './api'

export interface Cupom {
  id: number
  codigo: string
  tipoDesconto: 'Percentual' | 'ValorFixo'
  valorDesconto: number
  valorMinimoPedido: number | null
  limiteUtilizacoes: number | null
  utilizacoes: number
  dataInicio: string
  dataValidade: string
  ativo: boolean
  dataCriacao: string
  dataModificacao: string | null
}

export interface CriarCupomRequest {
  codigo: string
  tipoDesconto: 'Percentual' | 'ValorFixo'
  valorDesconto: number
  valorMinimoPedido: number | null
  limiteUtilizacoes: number | null
  dataInicio: string
  dataValidade: string
}

export interface ValidarCupomResponse {
  codigo: string
  subtotal: number
  desconto: number
  total: number
  mensagem: string
}
export interface ItemCupomDemonstracaoRequest {
  produtoId: number
  varianteProdutoId: number | null
  quantidade: number
}

const listar = async (): Promise<Cupom[]> => {
  const resposta = await api.get<Cupom[]>('/Cupons')
  return resposta.data
}

const obterPorId = async (id: number): Promise<Cupom> => {
  const resposta = await api.get<Cupom>(`/Cupons/${id}`)
  return resposta.data
}

const criar = async (dados: CriarCupomRequest): Promise<Cupom> => {
  const resposta = await api.post<Cupom>('/Cupons', dados)
  return resposta.data
}

const atualizar = async (
  id: number,
  dados: CriarCupomRequest
): Promise<void> => {
  await api.put(`/Cupons/${id}`, dados)
}

const alterarStatus = async (
  id: number,
  ativo: boolean
): Promise<void> => {
  await api.patch(`/Cupons/${id}/status`, null, {
    params: { ativo },
  })
}

const validarParaCliente = async (
  codigo: string
): Promise<ValidarCupomResponse> => {
  const resposta = await api.post<ValidarCupomResponse>(
    '/ValidacaoCupons/validar',
    { codigo }
  )

  return resposta.data
}
const validarParaDemonstracao = async (
  codigo: string,
  itens: ItemCupomDemonstracaoRequest[]
): Promise<ValidarCupomResponse> => {
  const resposta = await api.post<ValidarCupomResponse>(
    '/ValidacaoCupons/validar-demonstracao',
    {
      codigo,
      itens,
    }
  )

  return resposta.data
}

export default {
  listar,
  obterPorId,
  criar,
  atualizar,
  alterarStatus,
  validarParaCliente,
  validarParaDemonstracao,
}
