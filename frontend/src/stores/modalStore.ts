import { defineStore } from 'pinia'
import { ref } from 'vue'

type TipoModal = 'sucesso' | 'erro' | 'aviso' | 'confirmacao'

let resolverConfirmacao: ((resultado: boolean) => void) | null = null

export const useModalStore = defineStore('modal', () => {
  const aberto = ref(false)
  const tipo = ref<TipoModal>('aviso')
  const titulo = ref('')
  const mensagem = ref('')
  const textoConfirmar = ref('Confirmar')
  const textoCancelar = ref('Cancelar')

  function fechar(resultado = false) {
    aberto.value = false

    if (resolverConfirmacao) {
      resolverConfirmacao(resultado)
      resolverConfirmacao = null
    }
  }

  function alerta(
    texto: string,
    tipoAlerta: 'sucesso' | 'erro' | 'aviso' = 'aviso',
    tituloAlerta?: string,
  ) {
    tipo.value = tipoAlerta
    titulo.value = tituloAlerta ||
      (tipoAlerta === 'sucesso'
        ? 'Tudo certo!'
        : tipoAlerta === 'erro'
          ? 'Ocorreu um erro'
          : 'Atenção')
    mensagem.value = texto
    textoConfirmar.value = 'Entendi'
    aberto.value = true
  }

  function confirmar(
    texto: string,
    tituloConfirmacao = 'Confirmar ação',
    botaoConfirmar = 'Confirmar',
  ): Promise<boolean> {
    if (resolverConfirmacao) {
      resolverConfirmacao(false)
      resolverConfirmacao = null
    }

    tipo.value = 'confirmacao'
    titulo.value = tituloConfirmacao
    mensagem.value = texto
    textoConfirmar.value = botaoConfirmar
    textoCancelar.value = 'Cancelar'
    aberto.value = true

    return new Promise(resolve => {
      resolverConfirmacao = resolve
    })
  }

  return {
    aberto,
    tipo,
    titulo,
    mensagem,
    textoConfirmar,
    textoCancelar,
    fechar,
    alerta,
    confirmar,
  }
})
