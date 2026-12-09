import api from './api'

export interface LoginRequest {
  email: string
  senha: string
}

export interface CadastroRequest {
  nome: string
  email: string
  telefone: string
  senha: string
  confirmarSenha: string
}

export interface LoginResponse {
  token: string
  expiracao: string
  nome: string
  email: string
}

const login = async (
  dados: LoginRequest
): Promise<LoginResponse> => {
  const resposta = await api.post<LoginResponse>(
    '/Autenticacao/login',
    dados
  )

  return resposta.data
}

const acessarDemonstracao = async (): Promise<LoginResponse> => {
  const resposta = await api.post<LoginResponse>(
    '/Autenticacao/acessar-demonstracao'
  )

  return resposta.data
}
const cadastrar = async (
  dados: CadastroRequest
): Promise<void> => {
  await api.post(
    '/Autenticacao/cadastro',
    dados
  )
}

const logout = async (): Promise<void> => {
  await api.post('/Autenticacao/logout')
}

export default {
  login,
  acessarDemonstracao,
  cadastrar,
  logout,
}