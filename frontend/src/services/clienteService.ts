import api from './api'

export interface EnderecoCliente {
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

export interface Cliente {
  id: number
  nome: string
  email: string
  telefone: string
  ativo: boolean
  dataCriacao: string
  dataModificacao: string | null
  enderecos: EnderecoCliente[]
}

const listarClientes = async (): Promise<Cliente[]> => {
  const resposta = await api.get<Cliente[]>('/Clientes')
  return resposta.data
}

const obterClientePorId = async (id: number): Promise<Cliente> => {
  const resposta = await api.get<Cliente>(`/Clientes/${id}`)
  return resposta.data
}

const removerCliente = async (id: number): Promise<void> => {
  await api.delete(`/Clientes/${id}`)
}

export default {
  listarClientes,
  obterClientePorId,
  removerCliente,
}