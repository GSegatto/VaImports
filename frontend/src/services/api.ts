import axios, {
  type InternalAxiosRequestConfig,
} from 'axios'

const baseURL = (
  import.meta.env.VITE_API_URL ||
  'https://localhost:7246/api'
).replace(/\/+$/, '')

const TOKEN_KEY = 'vaimports_token'
const USUARIO_KEY = 'vaimports_usuario'

interface RespostaRenovacao {
  token: string
  expiracao: string
  nome: string
  email: string
}

interface ConfiguracaoComRetry extends InternalAxiosRequestConfig {
  _retry?: boolean
}

const api = axios.create({
  baseURL,
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
    Accept: 'application/json',
  },
})

let renovacaoEmAndamento: Promise<string> | null = null

function encerrarSessaoLocal() {
  const tinhaToken = !!localStorage.getItem(TOKEN_KEY)

  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(USUARIO_KEY)

  if (tinhaToken) {
    window.dispatchEvent(
      new Event('vaimports:sessao-expirada')
    )
  }
}

export function renovarTokenAcesso(): Promise<string> {
  if (!renovacaoEmAndamento) {
    renovacaoEmAndamento = axios
      .post<RespostaRenovacao>(
        `${baseURL}/Autenticacao/refresh`,
        {},
        {
          withCredentials: true,
          headers: {
            'Content-Type': 'application/json',
            Accept: 'application/json',
          },
        }
      )
      .then(resposta => {
        const novoToken = resposta.data.token

        if (!novoToken) {
          throw new Error('A API não retornou um novo token.')
        }

        localStorage.setItem(TOKEN_KEY, novoToken)

        const usuarioSalvo =
          localStorage.getItem(USUARIO_KEY)

        if (usuarioSalvo) {
          try {
            const usuario = JSON.parse(usuarioSalvo)

            localStorage.setItem(
              USUARIO_KEY,
              JSON.stringify({
                ...usuario,
                nome: resposta.data.nome,
                email: resposta.data.email,
                expiracao: resposta.data.expiracao,
              })
            )
          } catch {
            localStorage.removeItem(USUARIO_KEY)
          }
        }

        window.dispatchEvent(
          new CustomEvent('vaimports:token-renovado', {
            detail: { token: novoToken },
          })
        )

        return novoToken
      })
      .catch(error => {
        encerrarSessaoLocal()
        throw error
      })
  }

  const tentativaAtual = renovacaoEmAndamento

  return tentativaAtual.finally(() => {
    if (renovacaoEmAndamento === tentativaAtual) {
      renovacaoEmAndamento = null
    }
  })
}

api.interceptors.request.use(
  config => {
    const token = localStorage.getItem(TOKEN_KEY)

    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }

    return config
  },
  error => Promise.reject(error)
)

api.interceptors.response.use(
  resposta => resposta,
  async error => {
    const status = error?.response?.status
    const configOriginal =
      error?.config as ConfiguracaoComRetry | undefined

    if (!configOriginal || status !== 401) {
      return Promise.reject(error)
    }

    const url = String(configOriginal.url ?? '')

    const rotaAutenticacao =
      /\/Autenticacao\/(login|cadastro|refresh|logout)/i.test(url)

    if (rotaAutenticacao || configOriginal._retry) {
      return Promise.reject(error)
    }

    const tokenAtual = localStorage.getItem(TOKEN_KEY)

    if (!tokenAtual) {
      return Promise.reject(error)
    }

    configOriginal._retry = true

    try {
      const novoToken = await renovarTokenAcesso()

      configOriginal.headers.Authorization =
        `Bearer ${novoToken}`

      return api(configOriginal)
    } catch (erroRenovacao) {
      return Promise.reject(erroRenovacao)
    }
  }
)

export default api