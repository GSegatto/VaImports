import { computed, ref } from 'vue'
import { defineStore } from 'pinia'

import authService from '../services/authService'
import { renovarTokenAcesso } from '../services/api'

import type {
  CadastroRequest,
  LoginRequest,
} from '../services/authService'

const TOKEN_KEY = 'vaimports_token'
const USUARIO_KEY = 'vaimports_usuario'
const ANTECEDENCIA_RENOVACAO = 60 * 1000

interface UsuarioAutenticado {
  nome: string
  email: string
  expiracao: string
  administrador: boolean
  demonstracao: boolean
}

interface PayloadJwt {
  exp?: number
  demonstracao?: string | boolean
  role?: string | string[]
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string | string[]
}

let temporizadorExpiracao: ReturnType<typeof setTimeout> | null = null

export const useAuthStore = defineStore('auth', () => {
  const token = ref(
    localStorage.getItem(TOKEN_KEY)
  )

  const usuario = ref<UsuarioAutenticado | null>(
    carregarUsuario()
  )

  const carregando = ref(false)
  const erro = ref<string | null>(null)

  function obterPayloadDoToken(jwt: string): PayloadJwt | null {
    try {
      const partes = jwt.split('.')

      if (partes.length !== 3) {
        return null
      }

      const payloadBase64 = partes[1]
        .replace(/-/g, '+')
        .replace(/_/g, '/')

      const padding =
        '='.repeat(
          (4 - (payloadBase64.length % 4)) % 4
        )

      return JSON.parse(
        atob(payloadBase64 + padding)
      ) as PayloadJwt
    } catch {
      return null
    }
  }

  function tokenExpirado(jwt: string): boolean {
    const payload = obterPayloadDoToken(jwt)

    if (!payload || typeof payload.exp !== 'number') {
      return true
    }

    return payload.exp * 1000 <= Date.now()
  }

  function obterRoleDoToken(jwt: string): string | null {
    const payload = obterPayloadDoToken(jwt)

    if (!payload) {
      return null
    }

    const role =
      payload.role ??
      payload[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ]

    if (Array.isArray(role)) {
      return role[0] ?? null
    }

    return role ?? null
  }

  function usuarioDoToken(
    jwt: string
  ): UsuarioAutenticado | null {
    const role = obterRoleDoToken(jwt)
    const payload = obterPayloadDoToken(jwt)

    const usuarioSalvo =
      localStorage.getItem(USUARIO_KEY)

    if (!usuarioSalvo) {
      return null
    }

    try {
      const usuarioAtual =
        JSON.parse(usuarioSalvo) as Omit<
          UsuarioAutenticado,
          'administrador'
        >

      return {
        ...usuarioAtual,
        administrador:
          role === 'Administrador',
        demonstracao:
          payload?.demonstracao === 'true' ||
          payload?.demonstracao === true,
      }
    } catch {
      return null
    }
  }

  function carregarUsuario(): UsuarioAutenticado | null {
    const usuarioSalvo =
      localStorage.getItem(USUARIO_KEY)

    if (!usuarioSalvo) {
      return null
    }

    try {
      const usuarioAtual =
        JSON.parse(usuarioSalvo) as Partial<UsuarioAutenticado>

      const tokenSalvo =
        localStorage.getItem(TOKEN_KEY)

      if (tokenSalvo) {
        const role =
          obterRoleDoToken(tokenSalvo)

        return {
          nome: usuarioAtual.nome ?? '',
          email: usuarioAtual.email ?? '',
          expiracao: usuarioAtual.expiracao ?? '',
          administrador: role === 'Administrador',
          demonstracao:
            obterPayloadDoToken(tokenSalvo)?.demonstracao === 'true' ||
            obterPayloadDoToken(tokenSalvo)?.demonstracao === true,
        }
      }

      return {
        nome: usuarioAtual.nome ?? '',
        email: usuarioAtual.email ?? '',
        expiracao: usuarioAtual.expiracao ?? '',
        administrador: usuarioAtual.administrador === true,
        demonstracao: false,
      }
    } catch {
      localStorage.removeItem(USUARIO_KEY)
      return null
    }
  }

  function cancelarTemporizadorExpiracao() {
    if (temporizadorExpiracao !== null) {
      clearTimeout(temporizadorExpiracao)
      temporizadorExpiracao = null
    }
  }

  async function renovarSessaoAgendada() {
    try {
      const novoToken = await renovarTokenAcesso()

      token.value = novoToken
      usuario.value = carregarUsuario()

      agendarExpiracao(novoToken)
    } catch {
      // O serviço Axios já limpa a sessão e dispara o evento de expiração.
    }
  }

  function agendarExpiracao(jwt: string | null) {
    cancelarTemporizadorExpiracao()

    if (!jwt) {
      return
    }

    const payload = obterPayloadDoToken(jwt)

    if (!payload || typeof payload.exp !== 'number') {
      return
    }

    const tempoRestante =
      payload.exp * 1000 - Date.now()

    const tempoAteRenovacao = Math.max(
      0,
      tempoRestante - ANTECEDENCIA_RENOVACAO
    )

    temporizadorExpiracao = setTimeout(() => {
      void renovarSessaoAgendada()
    }, tempoAteRenovacao)
  }


  function verificarSessao(): boolean {
    if (!token.value) {
      return false
    }

    if (tokenExpirado(token.value)) {
      void renovarSessaoAgendada()
    } else {
      agendarExpiracao(token.value)
    }

    return true
  }

  const autenticado = computed(
    () => !!token.value && !tokenExpirado(token.value)
  )

  const administrador = computed(
    () => usuario.value?.administrador === true
  )

  const demonstracao = computed(
    () => usuario.value?.demonstracao === true
  )

  async function login(dados: LoginRequest) {
    carregando.value = true
    erro.value = null

    try {
      const resposta = await authService.login(dados)

      token.value = resposta.token

      const usuarioBase = {
        nome: resposta.nome,
        email: resposta.email,
        expiracao: resposta.expiracao,
      }

      localStorage.setItem(TOKEN_KEY, resposta.token)

      localStorage.setItem(
        USUARIO_KEY,
        JSON.stringify(usuarioBase)
      )

      const usuarioAtual = usuarioDoToken(resposta.token)

      usuario.value = usuarioAtual ?? {
        ...usuarioBase,
        administrador: false,
        demonstracao: false,
      }

      agendarExpiracao(resposta.token)

      return true
    } catch (error: any) {
      console.error('Erro ao realizar login:', error)

      erro.value =
        error?.response?.data?.mensagem ??
        'E-mail ou senha inválidos.'

      return false
    } finally {
      carregando.value = false
    }
  }

  async function acessarDemonstracao() {
    carregando.value = true
    erro.value = null

    try {
      const resposta = await authService.acessarDemonstracao()

      token.value = resposta.token

      const usuarioBase = {
        nome: resposta.nome,
        email: resposta.email,
        expiracao: resposta.expiracao,
      }

      localStorage.setItem(TOKEN_KEY, resposta.token)
      localStorage.setItem(
        USUARIO_KEY,
        JSON.stringify(usuarioBase)
      )

      usuario.value = usuarioDoToken(resposta.token) ?? {
        ...usuarioBase,
        administrador: false,
        demonstracao: true,
      }

      agendarExpiracao(resposta.token)

      return true
    } catch (error: any) {
      console.error('Erro ao acessar demonstração:', error)

      erro.value =
        error?.response?.data?.mensagem ??
        'Não foi possível iniciar a demonstração.'

      return false
    } finally {
      carregando.value = false
    }
  }
  async function cadastrar(dados: CadastroRequest) {
    carregando.value = true
    erro.value = null

    try {
      await authService.cadastrar(dados)
      return true
    } catch (error: any) {
      console.error('Erro ao realizar cadastro:', error)

      erro.value =
        error?.response?.data?.mensagem ??
        'Não foi possível realizar o cadastro.'

      return false
    } finally {
      carregando.value = false
    }
  }

  function logout() {
    cancelarTemporizadorExpiracao()

    token.value = null
    usuario.value = null

    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(USUARIO_KEY)
  }

  window.addEventListener(
    'vaimports:token-renovado',
    (evento: Event) => {
      const detalhe = (
        evento as CustomEvent<{ token: string }>
      ).detail

      if (!detalhe?.token) {
        return
      }

      token.value = detalhe.token
      usuario.value = carregarUsuario()
      agendarExpiracao(detalhe.token)
    }
  )

  if (token.value) {
    agendarExpiracao(token.value)
  }

  return {
    token,
    usuario,
    carregando,
    erro,
    autenticado,
    administrador,
    demonstracao,
    login,
    acessarDemonstracao,
    cadastrar,
    logout,
    verificarSessao,
  }
})