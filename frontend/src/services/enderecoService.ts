import api from './api'

export interface Endereco {
  id: number
  cep: string
  estado: string
  cidade: string
  bairro: string
  rua: string
  numero: string
  complemento: string | null
  principal: boolean
  dataCriacao: string
  dataModificacao: string | null
  clienteId: number
}

export interface EnderecoRequest {
  cep: string
  estado: string
  cidade: string
  bairro: string
  rua: string
  numero: string
  complemento: string
  principal: boolean
}

const listar = async (): Promise<Endereco[]> => {
  const resposta = await api.get<Endereco[]>('/Enderecos')
  return resposta.data
}

const obterPorId = async (
  enderecoId: number
): Promise<Endereco> => {
  const resposta = await api.get<Endereco>(
    `/Enderecos/${enderecoId}`
  )

  return resposta.data
}

const criar = async (
  dados: EnderecoRequest
): Promise<Endereco> => {
  const resposta = await api.post<Endereco>(
    '/Enderecos',
    dados
  )

  return resposta.data
}

const atualizar = async (
  enderecoId: number,
  dados: EnderecoRequest
): Promise<Endereco> => {
  const resposta = await api.put<Endereco>(
    `/Enderecos/${enderecoId}`,
    dados
  )

  return resposta.data
}

const remover = async (
  enderecoId: number
): Promise<void> => {
  await api.delete(`/Enderecos/${enderecoId}`)
}

export default {
  listar,
  obterPorId,
  criar,
  atualizar,
  remover,
}