
<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, onMounted, reactive, ref } from 'vue'
import AppHeader from '../components/AppHeader.vue'
import { useModalStore } from '../stores/modalStore'
import api from '../services/api'
import { useProdutoStore } from '../stores/produtoStore'
import type { Produto } from '../types/produto'
import type {
  ProdutoRequest,
  VarianteProdutoRequest,
  ImagemProdutoRequest,
} from '../services/produtoService'

interface Categoria {
  id: number
  nome: string
  ativo: boolean
}

interface UploadImagemResponse {
  imagemUrl: string
}

const produtoStore = useProdutoStore()
const modalStore = useModalStore()

const categorias = ref<Categoria[]>([])
const formularioAberto = ref(false)
const formularioRef = ref<HTMLElement | null>(null)
const produtoEditando = ref<number | null>(null)
const mensagem = ref('')
const erro = ref('')
const imagemPreview = ref('')
const enviandoImagem = ref(false)
const arquivoImagem = ref<HTMLInputElement | null>(null)
const possuiVariantes = ref(false)
const imagensGaleria = ref<ImagemProdutoRequest[]>([])
const arquivoGaleria = ref<HTMLInputElement | null>(null)
const enviandoGaleria = ref(false)

// Filtros da listagem de produtos
const buscaProdutos = ref('')
const categoriaFiltro = ref('todas')
const statusFiltro = ref('todos')
const ordenacaoProdutos = ref('padrao')

function normalizarTexto(valor: string | null | undefined): string {
  return (valor ?? '')
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLocaleLowerCase('pt-BR')
    .trim()
}

const produtosFiltrados = computed(() => {
  let resultado = [...produtoStore.produtos]
  const termo = normalizarTexto(buscaProdutos.value)

  if (termo) {
    resultado = resultado.filter(produto =>
      [
        produto.nome,
        produto.descricao,
        produto.categoriaNome,
      ].some(campo => normalizarTexto(campo).includes(termo))
    )
  }

  if (categoriaFiltro.value !== 'todas') {
    resultado = resultado.filter(
      produto => produto.categoriaId === Number(categoriaFiltro.value)
    )
  }

  if (statusFiltro.value === 'ativos') {
    resultado = resultado.filter(produto => produto.ativo)
  } else if (statusFiltro.value === 'inativos') {
    resultado = resultado.filter(produto => !produto.ativo)
  }

  switch (ordenacaoProdutos.value) {
    case 'nome-az':
      resultado.sort((a, b) =>
        a.nome.localeCompare(b.nome, 'pt-BR')
      )
      break

    case 'nome-za':
      resultado.sort((a, b) =>
        b.nome.localeCompare(a.nome, 'pt-BR')
      )
      break

    case 'preco-menor':
      resultado.sort((a, b) => a.preco - b.preco)
      break

    case 'preco-maior':
      resultado.sort((a, b) => b.preco - a.preco)
      break

    case 'estoque-menor':
      resultado.sort((a, b) => a.estoque - b.estoque)
      break

    case 'estoque-maior':
      resultado.sort((a, b) => b.estoque - a.estoque)
      break
  }

  return resultado
})

function limparFiltrosProdutos() {
  buscaProdutos.value = ''
  categoriaFiltro.value = 'todas'
  statusFiltro.value = 'todos'
  ordenacaoProdutos.value = 'padrao'
}

let previewTemporaria: string | null = null

const formulario = reactive<ProdutoRequest & {
  variantes: VarianteProdutoRequest[]
}>({
  nome: '',
  descricao: '',
  preco: 0,
  estoque: 0,
  peso: 0.1,
  altura: 1,
  largura: 1,
  comprimento: 1,
  imagemUrl: '',
  ativo: true,
  destaque: false,
  categoriaId: 0,
  variantes: [],
})

function limparPreviewTemporaria() {
  if (previewTemporaria) {
    URL.revokeObjectURL(previewTemporaria)
    previewTemporaria = null
  }
}

function limparFormulario() {
  limparPreviewTemporaria()

  produtoEditando.value = null
  formulario.nome = ''
  formulario.descricao = ''
  formulario.preco = 0
  formulario.estoque = 0
  formulario.peso = 0.1
  formulario.altura = 1
  formulario.largura = 1
  formulario.comprimento = 1
  formulario.imagemUrl = ''
  formulario.ativo = true
  formulario.destaque = false
  formulario.categoriaId = categorias.value[0]?.id ?? 0
  formulario.variantes = []
  imagensGaleria.value = []

  if (arquivoGaleria.value) {
    arquivoGaleria.value.value = ''
  }

  possuiVariantes.value = false
  imagemPreview.value = ''

  if (arquivoImagem.value) {
    arquivoImagem.value.value = ''
  }
}

async function abrirCadastro() {
  limparFormulario()
  mensagem.value = ''
  erro.value = ''
  formularioAberto.value = true

  await nextTick()

  formularioRef.value?.scrollIntoView({
    behavior: 'smooth',
    block: 'start',
  })
}

async function editarProduto(produto: Produto) {
  limparPreviewTemporaria()

  produtoEditando.value = produto.id
  formulario.nome = produto.nome
  formulario.descricao = produto.descricao
  formulario.preco = produto.preco
  formulario.estoque = produto.estoque
  formulario.peso = produto.peso
  formulario.altura = produto.altura
  formulario.largura = produto.largura
  formulario.comprimento = produto.comprimento
  formulario.imagemUrl = produto.imagemUrl ?? ''
  formulario.ativo = produto.ativo
  formulario.destaque = produto.destaque
  formulario.categoriaId = produto.categoriaId

  formulario.variantes = (produto.variantes ?? []).map(variante => ({
    id: variante.id,
    nome: variante.nome,
    preco: variante.preco,
    estoque: variante.estoque,
    ativo: variante.ativo,
  }))

  possuiVariantes.value = formulario.variantes.length > 0

  imagensGaleria.value = (produto.imagens ?? [])
    .slice()
    .sort((a, b) => a.ordem - b.ordem)
    .map(imagem => ({
      id: imagem.id,
      imagemUrl: imagem.imagemUrl,
      ordem: imagem.ordem,
    }))

  if (arquivoGaleria.value) {
    arquivoGaleria.value.value = ''
  }

  imagemPreview.value = produto.imagemUrl ?? ''

  if (arquivoImagem.value) {
    arquivoImagem.value.value = ''
  }

  mensagem.value = ''
  erro.value = ''
  formularioAberto.value = true

  await nextTick()

  formularioRef.value?.scrollIntoView({
    behavior: 'smooth',
    block: 'start',
  })
}

function fecharFormulario() {
  formularioAberto.value = false
  erro.value = ''
  limparPreviewTemporaria()
}

function alternarVariantes() {
  if (possuiVariantes.value && formulario.variantes.length === 0) {
    adicionarVariante()
  }
}

function adicionarVariante() {
  formulario.variantes.push({
    nome: '',
    preco: 0,
    estoque: 0,
    ativo: true,
  })
}

function removerVariante(index: number) {
  formulario.variantes.splice(index, 1)
}

async function selecionarImagem(event: Event) {
  const input = event.target as HTMLInputElement
  const arquivo = input.files?.[0]

  if (!arquivo) return

  erro.value = ''

  const tiposPermitidos = [
    'image/jpeg',
    'image/png',
    'image/webp',
  ]

  if (!tiposPermitidos.includes(arquivo.type)) {
    erro.value = 'Formato inválido. Selecione JPG, PNG ou WEBP.'
    input.value = ''
    return
  }

  if (arquivo.size > 5 * 1024 * 1024) {
    erro.value = 'A imagem deve ter no máximo 5 MB.'
    input.value = ''
    return
  }

  limparPreviewTemporaria()

  previewTemporaria = URL.createObjectURL(arquivo)
  imagemPreview.value = previewTemporaria

  const dados = new FormData()
  dados.append('arquivo', arquivo)

  enviandoImagem.value = true

  try {
    const resposta = await api.post<UploadImagemResponse>(
      '/Produtos/upload-imagem',
      dados,
      {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      }
    )

    formulario.imagemUrl = resposta.data.imagemUrl

    limparPreviewTemporaria()
    imagemPreview.value = resposta.data.imagemUrl

  } catch (error: unknown) {
    console.error('Erro ao enviar imagem:', error)

    const erroApi = error as {
      response?: {
        data?: {
          mensagem?: string
        }
      }
    }

    modalStore.alerta(
      erroApi.response?.data?.mensagem ??
        'Não foi possível enviar a imagem. Verifique sua conexão e tente novamente.',
      'erro',
      'Erro ao enviar imagem'
    )

    imagemPreview.value = formulario.imagemUrl ?? ''
    limparPreviewTemporaria()
    input.value = ''

  } finally {
    enviandoImagem.value = false
  }
}

function removerImagem() {
  formulario.imagemUrl = ''
  imagemPreview.value = ''
  limparPreviewTemporaria()

  if (arquivoImagem.value) {
    arquivoImagem.value.value = ''
  }
}

async function selecionarImagensGaleria(event: Event) {
  const input = event.target as HTMLInputElement
  const arquivos = Array.from(input.files ?? [])

  if (arquivos.length === 0) return

  erro.value = ''

  if (imagensGaleria.value.length + arquivos.length > 10) {
    erro.value = 'Você pode adicionar no máximo 10 imagens complementares.'
    input.value = ''
    return
  }

  const tiposPermitidos = [
    'image/jpeg',
    'image/png',
    'image/webp',
  ]

  for (const arquivo of arquivos) {
    if (!tiposPermitidos.includes(arquivo.type)) {
      erro.value = 'Formato inválido. Selecione apenas JPG, PNG ou WEBP.'
      input.value = ''
      return
    }

    if (arquivo.size > 5 * 1024 * 1024) {
      erro.value = 'Cada imagem deve ter no máximo 5 MB.'
      input.value = ''
      return
    }
  }

  enviandoGaleria.value = true

  try {
    for (const arquivo of arquivos) {
      const dados = new FormData()
      dados.append('arquivo', arquivo)

      const resposta = await api.post<UploadImagemResponse>(
        '/Produtos/upload-imagem',
        dados,
        {
          headers: {
            'Content-Type': 'multipart/form-data',
          },
        }
      )

      imagensGaleria.value.push({
        id: null,
        imagemUrl: resposta.data.imagemUrl,
        ordem: imagensGaleria.value.length,
      })
    }
  } catch (error: unknown) {
    console.error('Erro ao enviar imagens da galeria:', error)

    const erroApi = error as {
      response?: {
        data?: {
          mensagem?: string
        }
      }
    }

    modalStore.alerta(
      erroApi.response?.data?.mensagem ??
        'Não foi possível enviar todas as imagens da galeria.',
      'erro',
      'Erro ao enviar imagens'
    )
  } finally {
    enviandoGaleria.value = false
    input.value = ''
  }
}

function removerImagemGaleria(index: number) {
  imagensGaleria.value.splice(index, 1)

  imagensGaleria.value = imagensGaleria.value.map(
    (imagem, ordem) => ({
      ...imagem,
      ordem,
    })
  )
}
function validarVariantes(): boolean {
  if (!possuiVariantes.value) {
    return true
  }

  if (formulario.variantes.length === 0) {
    erro.value = 'Adicione pelo menos uma capacidade.'
    return false
  }

  const nomes = formulario.variantes.map(
    variante => variante.nome.trim().toLowerCase()
  )

  if (nomes.some(nome => !nome)) {
    erro.value = 'Informe o nome de todas as capacidades.'
    return false
  }

  if (new Set(nomes).size !== nomes.length) {
    erro.value = 'Não é permitido cadastrar capacidades repetidas.'
    return false
  }

  for (const variante of formulario.variantes) {
    if (!Number.isFinite(variante.preco) || variante.preco <= 0) {
      erro.value = `Informe um preço válido para ${variante.nome}.`
      return false
    }

    if (
      !Number.isInteger(variante.estoque) ||
      variante.estoque < 0
    ) {
      erro.value = `Informe um estoque válido para ${variante.nome}.`
      return false
    }
  }

  if (!formulario.variantes.some(variante => variante.ativo)) {
    erro.value = 'Mantenha pelo menos uma capacidade ativa.'
    return false
  }

  return true
}

async function salvarProduto() {
  erro.value = ''
  mensagem.value = ''

  if (enviandoImagem.value || enviandoGaleria.value) {
    erro.value = 'Aguarde o envio das imagens terminar.'
    return
  }

  if (!formulario.categoriaId) {
    erro.value = 'Selecione uma categoria.'
    return
  }

  if (
    formulario.peso <= 0 ||
    formulario.altura <= 0 ||
    formulario.largura <= 0 ||
    formulario.comprimento <= 0
  ) {
    erro.value = 'Peso e dimensões devem ser maiores que zero.'
    return
  }

  if (!validarVariantes()) {
    return
  }

  const variantes = possuiVariantes.value
    ? formulario.variantes.map(variante => ({
        ...variante,
        nome: variante.nome.trim(),
      }))
    : []

  const variantesAtivas = variantes.filter(variante => variante.ativo)

  const dados: ProdutoRequest = {
    ...formulario,
    preco: possuiVariantes.value
      ? Math.min(...variantesAtivas.map(variante => variante.preco))
      : formulario.preco,
    estoque: possuiVariantes.value
      ? variantesAtivas.reduce(
          (total, variante) => total + variante.estoque,
          0
        )
      : formulario.estoque,
    imagemUrl: formulario.imagemUrl?.trim() || null,
    variantes,
    imagens: imagensGaleria.value.map((imagem, ordem) => ({
      ...imagem,
      ordem,
    })),
  }

  try {
    if (produtoEditando.value !== null) {
      await produtoStore.atualizarProduto(
        produtoEditando.value,
        dados
      )

      modalStore.alerta(
        'Produto atualizado com sucesso!',
        'sucesso',
        'Produto atualizado'
      )

    } else {
      await produtoStore.criarProduto(dados)

      modalStore.alerta(
        'Produto cadastrado com sucesso!',
        'sucesso',
        'Produto cadastrado'
      )
    }

    formularioAberto.value = false
    limparPreviewTemporaria()
    await produtoStore.carregarProdutos()

  } catch (error) {
    console.error('Erro ao salvar produto:', error)

    modalStore.alerta(
      'Não foi possível salvar o produto. Verifique os dados e tente novamente.',
      'erro',
      'Erro ao salvar produto'
    )
  }
}

async function excluirProduto(produto: Produto) {
  const confirmar = await modalStore.confirmar(
    `Tem certeza que deseja excluir "${produto.nome}"?`,
    'Excluir produto',
    'Excluir produto',
  )

  if (!confirmar) return

  mensagem.value = ''
  erro.value = ''

  try {
    await produtoStore.removerProduto(produto.id)

    modalStore.alerta(
      'Produto excluído com sucesso!',
      'sucesso',
      'Produto excluído'
    )

  } catch (error) {
    console.error('Erro ao excluir produto:', error)

    modalStore.alerta(
      'Não foi possível excluir o produto.',
      'erro',
      'Erro ao excluir produto'
    )
  }
}

function formatarPreco(preco: number) {
  return preco.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}

onMounted(async () => {
  try {
    const [respostaCategorias] = await Promise.all([
      api.get<Categoria[]>('/Categorias'),
      produtoStore.carregarProdutos(),
    ])

    categorias.value = respostaCategorias.data.filter(
      categoria => categoria.ativo
    )

    if (!formulario.categoriaId) {
      formulario.categoriaId = categorias.value[0]?.id ?? 0
    }

  } catch (error) {
    console.error('Erro ao carregar dados administrativos:', error)

    modalStore.alerta(
      'Não foi possível carregar os dados. Atualize a página.',
      'erro',
      'Erro ao carregar produtos'
    )
  }
})

onBeforeUnmount(() => {
  limparPreviewTemporaria()
})
</script>

<template>
  <div class="min-h-screen bg-slate-50 text-slate-900">
    <AppHeader />

    <main class="mx-auto max-w-7xl px-6 py-10 lg:px-8">
      <div class="mb-8 flex flex-col justify-between gap-5 sm:flex-row sm:items-center">
        <div>
          <p class="mb-2 text-xs font-semibold uppercase tracking-wider text-[#045322]">
            Administração
          </p>

          <h1 class="text-[30px] font-bold leading-tight tracking-tight text-slate-900">
            Gerenciar produtos
          </h1>

          <p class="mt-2 text-sm leading-relaxed text-slate-500">
            Cadastre, edite e organize os produtos da VaImports.
          </p>
        </div>

        <button
          type="button"
          class="inline-flex items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#033f1a]"
          @click="abrirCadastro"
        >
          <i class="bi bi-plus-lg"></i>
          Novo produto
        </button>
      </div>

      <div
        v-if="mensagem"
        class="mb-6 rounded-xl border border-green-200 bg-green-50 px-4 py-3 text-sm text-green-800"
      >
        {{ mensagem }}
      </div>

      <div
        v-if="erro && !formularioAberto"
        class="mb-6 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
      >
        {{ erro }}
      </div>

      <section class="mb-8 grid grid-cols-1 gap-4 sm:grid-cols-3">
        <div class="rounded-2xl border border-slate-200 bg-white p-5">
          <p class="text-sm text-slate-500">Total de produtos</p>
          <p class="mt-2 text-3xl font-bold text-slate-900">
            {{ produtoStore.produtos.length }}
          </p>
        </div>

        <div class="rounded-2xl border border-slate-200 bg-white p-5">
          <p class="text-sm text-slate-500">Produtos ativos</p>
          <p class="mt-2 text-3xl font-bold text-[#045322]">
            {{ produtoStore.produtosAtivos.length }}
          </p>
        </div>

        <div class="rounded-2xl border border-slate-200 bg-white p-5">
          <p class="text-sm text-slate-500">Em destaque</p>
          <p class="mt-2 text-3xl font-bold text-slate-900">
            {{ produtoStore.produtos.filter(p => p.destaque).length }}
          </p>
        </div>
      </section>

      <section ref="formularioRef"
        v-if="formularioAberto"
        class="mb-8 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
      >
        <div class="mb-6 flex items-center justify-between gap-4">
          <div>
            <h2 class="text-lg font-semibold text-slate-900">
              {{ produtoEditando !== null ? 'Editar produto' : 'Cadastrar produto' }}
            </h2>

            <p class="mt-1 text-sm text-slate-500">
              Preencha as informações do produto.
            </p>
          </div>

          <button
            type="button"
            class="rounded-lg p-2 text-slate-400 transition hover:bg-slate-100 hover:text-slate-700"
            aria-label="Fechar formulário"
            @click="fecharFormulario"
          >
            <i class="bi bi-x-lg"></i>
          </button>
        </div>

        <form
          class="grid grid-cols-1 gap-5 md:grid-cols-2"
          @submit.prevent="salvarProduto"
        >
          <div class="md:col-span-2">
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Nome do produto *
            </label>

            <input
              v-model="formulario.nome"
              type="text"
              maxlength="150"
              required
              placeholder="Ex.: iPhone 17 Pro Max"
              class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            />
          </div>

          <div class="md:col-span-2">
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Descrição
            </label>

            <textarea
              v-model="formulario.descricao"
              rows="3"
              maxlength="1000"
              placeholder="Descreva as características do produto..."
              class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            ></textarea>
          </div>

          <div class="md:col-span-2">
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Imagem do produto
            </label>

            <div class="flex flex-col gap-4 rounded-xl border border-dashed border-slate-300 bg-slate-50 p-4 sm:flex-row sm:items-center">
              <div class="flex h-36 w-36 shrink-0 items-center justify-center overflow-hidden rounded-xl border border-slate-200 bg-white">
                <img
                  v-if="imagemPreview"
                  :src="imagemPreview"
                  alt="Prévia da imagem do produto"
                  class="h-full w-full object-contain"
                />

                <div
                  v-else
                  class="flex flex-col items-center gap-2 text-slate-300"
                >
                  <i class="bi bi-image text-4xl"></i>
                  <span class="text-xs">Sem imagem</span>
                </div>
              </div>

              <div class="flex flex-col items-start gap-3">
                <input
                  ref="arquivoImagem"
                  type="file"
                  accept="image/jpeg,image/png,image/webp"
                  class="hidden"
                  :disabled="enviandoImagem"
                  @change="selecionarImagem"
                />

                <button
                  type="button"
                  :disabled="enviandoImagem"
                  class="inline-flex items-center gap-2 rounded-lg bg-[#E6F2E9] px-4 py-2.5 text-sm font-semibold text-[#045322] transition hover:bg-[#d6eadb] disabled:opacity-50"
                  @click="arquivoImagem?.click()"
                >
                  <i class="bi bi-upload"></i>
                  Selecionar imagem
                </button>

                <p class="text-xs text-slate-500">
                  Formatos aceitos: JPG, PNG e WEBP. Máximo de 5 MB.
                </p>

                <p
                  v-if="enviandoImagem"
                  class="flex items-center gap-2 text-sm font-medium text-[#045322]"
                >
                  <i class="bi bi-arrow-repeat animate-spin"></i>
                  Enviando imagem...
                </p>

                <p
                  v-else-if="formulario.imagemUrl"
                  class="flex items-center gap-2 text-sm font-medium text-green-700"
                >
                  <i class="bi bi-check-circle-fill"></i>
                  Imagem enviada com sucesso
                </p>

                <button
                  v-if="imagemPreview"
                  type="button"
                  class="text-sm font-medium text-red-600 hover:text-red-700"
                  @click="removerImagem"
                >
                  Remover imagem
                </button>
              </div>
            </div>
          </div>

          <div class="md:col-span-2">
            <div class="mb-3 flex items-center justify-between gap-3">
              <div>
                <label class="block text-sm font-semibold text-slate-700">
                  Galeria de imagens
                </label>
                <p class="mt-1 text-xs text-slate-500">
                  Fotos complementares exibidas na página do produto.
                </p>
              </div>
              <span class="text-xs text-slate-500">
                {{ imagensGaleria.length }}/10
              </span>
            </div>

            <div class="rounded-xl border border-slate-200 bg-white p-4">
              <input
                ref="arquivoGaleria"
                type="file"
                accept="image/jpeg,image/png,image/webp"
                multiple
                class="hidden"
                :disabled="enviandoGaleria || imagensGaleria.length >= 10"
                @change="selecionarImagensGaleria"
              />

              <button
                type="button"
                :disabled="enviandoGaleria || imagensGaleria.length >= 10"
                class="mb-4 inline-flex items-center gap-2 rounded-lg bg-[#E6F2E9] px-4 py-2.5 text-sm font-semibold text-[#045322] hover:bg-[#d6eadb] disabled:opacity-50"
                @click="arquivoGaleria?.click()"
              >
                <i class="bi bi-images"></i>
                Adicionar fotos
              </button>

              <p
                v-if="enviandoGaleria"
                class="mb-3 text-sm font-medium text-[#045322]"
              >
                <i class="bi bi-arrow-repeat animate-spin"></i>
                Enviando imagens...
              </p>

              <div
                v-if="imagensGaleria.length > 0"
                class="grid grid-cols-2 gap-3 sm:grid-cols-3 md:grid-cols-5"
              >
                <div
                  v-for="(imagem, index) in imagensGaleria"
                  :key="imagem.id ?? imagem.imagemUrl"
                  class="overflow-hidden rounded-xl border border-slate-200 bg-slate-50"
                >
                  <div class="aspect-square">
                    <img
                      :src="imagem.imagemUrl"
                      :alt="`Imagem complementar ${index + 1}`"
                      class="h-full w-full object-contain p-2"
                    />
                  </div>

                  <div class="flex items-center justify-between border-t border-slate-200 px-2 py-2">
                    <span class="text-xs text-slate-500">
                      Foto {{ index + 1 }}
                    </span>
                    <button
                      type="button"
                      title="Remover imagem"
                      class="flex h-7 w-7 items-center justify-center rounded-lg text-red-500 hover:bg-red-50"
                      @click="removerImagemGaleria(index)"
                    >
                      <i class="bi bi-trash"></i>
                    </button>
                  </div>
                </div>
              </div>

              <p v-else class="py-5 text-center text-sm text-slate-400">
                Nenhuma foto complementar adicionada.
              </p>

              <p class="mt-3 text-xs text-slate-400">
                JPG, PNG ou WEBP. Máximo de 5 MB por foto.
              </p>
            </div>
          </div>
          <div>
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Categoria *
            </label>

            <select
              v-model.number="formulario.categoriaId"
              required
              class="w-full rounded-xl border border-slate-300 bg-white px-4 py-3 text-sm outline-none focus:border-[#045322]"
            >
              <option :value="0" disabled>Selecione uma categoria</option>

              <option
                v-for="categoria in categorias.filter(c => normalizarTexto(c.nome) !== 'todos')"
                :key="categoria.id"
                :value="categoria.id"
              >
                {{ categoria.nome }}
              </option>
            </select>
          </div>

          <div class="flex items-center">
            <label class="flex cursor-pointer items-center gap-3 text-sm text-slate-700">
              <input
                v-model="possuiVariantes"
                type="checkbox"
                class="h-4 w-4 accent-[#045322]"
                @change="alternarVariantes"
              />
              <span>
                <span class="block font-medium">Produto com capacidades</span>
                <span class="block text-xs text-slate-500">
                  Ex.: 256 GB, 512 GB, 1 TB
                </span>
              </span>
            </label>
          </div>

          <template v-if="!possuiVariantes">
            <div>
              <label class="mb-2 block text-sm font-medium text-slate-700">
                Preço (R$) *
              </label>

              <input
                v-model.number="formulario.preco"
                type="number"
                min="0.01"
                step="0.01"
                required
                class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none focus:border-[#045322]"
              />
            </div>

            <div>
              <label class="mb-2 block text-sm font-medium text-slate-700">
                Estoque *
              </label>

              <input
                v-model.number="formulario.estoque"
                type="number"
                min="0"
                step="1"
                required
                class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none focus:border-[#045322]"
              />
            </div>
          </template>

          <div
            v-else
            class="space-y-4 rounded-xl border border-slate-200 bg-slate-50 p-4 md:col-span-2"
          >
            <div class="flex flex-col justify-between gap-3 sm:flex-row sm:items-center">
              <div>
                <h3 class="font-semibold text-slate-800">
                  Capacidades e preços
                </h3>
                <p class="mt-1 text-xs text-slate-500">
                  Defina o preço e o estoque de cada capacidade.
                </p>
              </div>

              <button
                type="button"
                class="inline-flex items-center justify-center gap-2 rounded-lg bg-[#045322] px-4 py-2.5 text-sm font-semibold text-white transition hover:bg-[#033f1a]"
                @click="adicionarVariante"
              >
                <i class="bi bi-plus-lg"></i>
                Adicionar capacidade
              </button>
            </div>

            <div
              v-if="formulario.variantes.length === 0"
              class="rounded-lg border border-dashed border-slate-300 bg-white px-4 py-8 text-center"
            >
              <i class="bi bi-layers text-2xl text-slate-300"></i>
              <p class="mt-2 text-sm text-slate-600">
                Nenhuma capacidade adicionada.
              </p>
            </div>

            <div
              v-for="(variante, index) in formulario.variantes"
              :key="variante.id ?? `nova-${index}`"
              class="grid grid-cols-1 items-end gap-3 rounded-lg border border-slate-200 bg-white p-4 sm:grid-cols-2 lg:grid-cols-[1.3fr_1fr_0.8fr_auto_auto]"
            >
              <div>
                <label class="mb-1.5 block text-xs font-medium text-slate-600">
                  Capacidade *
                </label>

                <input
                  v-model="variante.nome"
                  type="text"
                  maxlength="50"
                  required
                  placeholder="Ex.: 256 GB"
                  class="w-full rounded-lg border border-slate-300 px-3 py-2.5 text-sm outline-none focus:border-[#045322]"
                />
              </div>

              <div>
                <label class="mb-1.5 block text-xs font-medium text-slate-600">
                  Preço (R$) *
                </label>

                <input
                  v-model.number="variante.preco"
                  type="number"
                  min="0.01"
                  step="0.01"
                  required
                  class="w-full rounded-lg border border-slate-300 px-3 py-2.5 text-sm outline-none focus:border-[#045322]"
                />
              </div>

              <div>
                <label class="mb-1.5 block text-xs font-medium text-slate-600">
                  Estoque *
                </label>

                <input
                  v-model.number="variante.estoque"
                  type="number"
                  min="0"
                  step="1"
                  required
                  class="w-full rounded-lg border border-slate-300 px-3 py-2.5 text-sm outline-none focus:border-[#045322]"
                />
              </div>

              <label class="flex items-center gap-2 pb-2 text-sm text-slate-600">
                <input
                  v-model="variante.ativo"
                  type="checkbox"
                  class="h-4 w-4 accent-[#045322]"
                />
                Ativa
              </label>

              <button
                type="button"
                class="inline-flex items-center justify-center gap-2 rounded-lg border border-red-200 px-3 py-2.5 text-sm text-red-600 transition hover:bg-red-50"
                title="Remover capacidade"
                aria-label="Remover capacidade"
                @click="removerVariante(index)"
              >
                <i class="bi bi-trash"></i>
                <span class="sm:hidden">Remover</span>
              </button>
            </div>

            <div class="grid grid-cols-1 gap-3 border-t border-slate-200 pt-4 sm:grid-cols-2">
              <div class="rounded-lg bg-white p-3">
                <p class="text-xs text-slate-500">
                  Menor preço entre capacidades ativas
                </p>
                <p class="mt-1 font-semibold text-[#045322]">
                  {{ formatarPreco(
                    formulario.variantes
                      .filter(v => v.ativo)
                      .reduce(
                        (menor, v) => menor === null || v.preco < menor
                          ? v.preco
                          : menor,
                        null as number | null
                      ) ?? 0
                  ) }}
                </p>
              </div>

              <div class="rounded-lg bg-white p-3">
                <p class="text-xs text-slate-500">
                  Estoque total das capacidades ativas
                </p>
                <p class="mt-1 font-semibold text-slate-800">
                  {{ formulario.variantes
                    .filter(v => v.ativo)
                    .reduce((total, v) => total + (Number(v.estoque) || 0), 0)
                  }} unidades
                </p>
              </div>
            </div>

            <p class="text-xs leading-relaxed text-slate-500">
              O preço principal do produto será o menor preço entre as capacidades
              ativas. O estoque principal será a soma dos estoques ativos.
            </p>
          </div>

          <div>
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Peso (kg) *
            </label>

            <input
              v-model.number="formulario.peso"
              type="number"
              min="0.001"
              step="0.001"
              required
              class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none focus:border-[#045322]"
            />
          </div>

          <div>
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Altura (cm) *
            </label>

            <input
              v-model.number="formulario.altura"
              type="number"
              min="0.001"
              step="0.1"
              required
              class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none focus:border-[#045322]"
            />
          </div>

          <div>
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Largura (cm) *
            </label>

            <input
              v-model.number="formulario.largura"
              type="number"
              min="0.001"
              step="0.1"
              required
              class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none focus:border-[#045322]"
            />
          </div>

          <div>
            <label class="mb-2 block text-sm font-medium text-slate-700">
              Comprimento (cm) *
            </label>

            <input
              v-model.number="formulario.comprimento"
              type="number"
              min="0.001"
              step="0.1"
              required
              class="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm outline-none focus:border-[#045322]"
            />
          </div>

          <div class="flex flex-col justify-center gap-3 md:col-span-2 sm:flex-row sm:justify-start">
            <label class="flex items-center gap-2 text-sm text-slate-700">
              <input
                v-model="formulario.ativo"
                type="checkbox"
                class="h-4 w-4 accent-[#045322]"
              />
              Produto ativo
            </label>

            <label class="flex items-center gap-2 text-sm text-slate-700">
              <input
                v-model="formulario.destaque"
                type="checkbox"
                class="h-4 w-4 accent-[#045322]"
              />
              Exibir na página inicial como destaque
            </label>
          </div>

          <div
            v-if="erro"
            class="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700 md:col-span-2"
          >
            {{ erro }}
          </div>

          <div class="flex flex-col-reverse gap-3 border-t border-slate-100 pt-5 sm:flex-row sm:justify-end md:col-span-2">
            <button
              type="button"
              class="rounded-xl border border-slate-300 px-5 py-3 text-sm font-semibold text-slate-600 transition hover:bg-slate-50"
              @click="fecharFormulario"
            >
              Cancelar
            </button>

            <button
              type="submit"
              :disabled="produtoStore.salvando || enviandoImagem"
              class="rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#033f1a] disabled:cursor-not-allowed disabled:opacity-60"
            >
              {{
                enviandoImagem
                  ? 'Enviando imagem...'
                  : produtoStore.salvando
                    ? 'Salvando...'
                    : produtoEditando !== null
                      ? 'Salvar alterações'
                      : 'Cadastrar produto'
              }}
            </button>
          </div>
        </form>
      </section>

      <section class="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div class="border-b border-slate-100 px-6 py-5">
          <h2 class="text-lg font-semibold text-slate-900">
            Produtos cadastrados
          </h2>

          <p class="mt-1 text-sm text-slate-500">
            Gerencie os produtos disponíveis na loja.
          </p>
        </div>

        <div class="border-b border-slate-100 bg-slate-50/70 px-6 py-5">
          <div class="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
            <div class="sm:col-span-2 xl:col-span-1">
              <label class="mb-1.5 block text-xs font-semibold text-slate-600">
                Buscar produto
              </label>
              <div class="relative">
                <i class="bi bi-search absolute left-3 top-1/2 -translate-y-1/2 text-slate-400"></i>
                <input
                  v-model="buscaProdutos"
                  type="search"
                  placeholder="Nome, descrição ou categoria..."
                  class="w-full rounded-xl border border-slate-200 bg-white py-2.5 pl-9 pr-3 text-sm text-slate-700 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>
            </div>

            <div>
              <label class="mb-1.5 block text-xs font-semibold text-slate-600">
                Categoria
              </label>
              <select
                v-model="categoriaFiltro"
                class="w-full rounded-xl border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
              >
                <option value="todas">Todas as categorias</option>
                <option
                  v-for="categoria in categorias.filter(c => normalizarTexto(c.nome) !== 'todos')"
                  
                  :key="categoria.id"
                  :value="String(categoria.id)"
                >
                  {{ categoria.nome }}
                </option>
              </select>
            </div>

            <div>
              <label class="mb-1.5 block text-xs font-semibold text-slate-600">
                Situação
              </label>
              <select
                v-model="statusFiltro"
                class="w-full rounded-xl border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
              >
                <option value="todos">Todos os produtos</option>
                <option value="ativos">Somente ativos</option>
                <option value="inativos">Somente inativos</option>
              </select>
            </div>

            <div>
              <label class="mb-1.5 block text-xs font-semibold text-slate-600">
                Ordenar por
              </label>
              <select
                v-model="ordenacaoProdutos"
                class="w-full rounded-xl border border-slate-200 bg-white px-3 py-2.5 text-sm text-slate-700 outline-none focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
              >
                <option value="padrao">Ordem padrão</option>
                <option value="nome-az">Nome: A até Z</option>
                <option value="nome-za">Nome: Z até A</option>
                <option value="preco-menor">Menor preço</option>
                <option value="preco-maior">Maior preço</option>
                <option value="estoque-menor">Menor estoque</option>
                <option value="estoque-maior">Maior estoque</option>
              </select>
            </div>
          </div>

          <div class="mt-4 flex flex-wrap items-center justify-between gap-3">
            <p class="text-xs text-slate-500">
              Exibindo
              <strong class="text-slate-700">{{ produtosFiltrados.length }}</strong>
              de
              <strong class="text-slate-700">{{ produtoStore.produtos.length }}</strong>
              produtos
            </p>

            <button
              type="button"
              class="inline-flex items-center gap-1.5 text-xs font-semibold text-[#045322] transition hover:text-[#033d19]"
              @click="limparFiltrosProdutos"
            >
              <i class="bi bi-arrow-counterclockwise"></i>
              Limpar filtros
            </button>
          </div>
        </div>

        <div
          v-if="produtoStore.carregando"
          class="px-6 py-12 text-center text-sm text-slate-500"
        >
          Carregando produtos...
        </div>

        <div
          v-else-if="produtoStore.produtos.length === 0"
          class="px-6 py-12 text-center"
        >
          <i class="bi bi-box-seam text-4xl text-slate-300"></i>

          <p class="mt-3 font-medium text-slate-700">
            Nenhum produto cadastrado.
          </p>

          <p class="mt-1 text-sm text-slate-500">
            Clique em Novo produto para começar.
          </p>
        </div>

        <div v-else-if="produtosFiltrados.length > 0" class="divide-y divide-slate-100">
          <article
            v-for="produto in produtosFiltrados"
            :key="produto.id"
            class="flex flex-col gap-4 p-5 sm:flex-row sm:items-center sm:justify-between"
          >
            <div class="flex min-w-0 items-center gap-4">
              <div class="h-20 w-20 shrink-0 overflow-hidden rounded-xl bg-slate-100">
                <img
                  v-if="produto.imagemUrl"
                  :src="produto.imagemUrl"
                  :alt="produto.nome"
                  class="h-full w-full object-contain"
                />

                <div
                  v-else
                  class="flex h-full w-full items-center justify-center text-2xl text-slate-300"
                >
                  <i class="bi bi-image"></i>
                </div>
              </div>

              <div class="min-w-0">
                <h3 class="truncate font-semibold text-slate-900">
                  {{ produto.nome }}
                </h3>

                <p class="mt-1 text-sm text-slate-500">
                  {{ produto.categoriaNome }}
                </p>

                <p class="mt-1 font-semibold text-[#045322]">
                  {{ formatarPreco(produto.preco) }}
                </p>

                <div class="mt-2 flex flex-wrap gap-2">
                  <span
                    class="rounded-full px-2.5 py-1 text-xs font-medium"
                    :class="produto.ativo
                      ? 'bg-green-50 text-green-700'
                      : 'bg-slate-100 text-slate-600'"
                  >
                    {{ produto.ativo ? 'Ativo' : 'Inativo' }}
                  </span>

                  <span
                    v-if="produto.destaque"
                    class="rounded-full bg-amber-50 px-2.5 py-1 text-xs font-medium text-amber-700"
                  >
                    Destaque
                  </span>

                  <span class="rounded-full bg-slate-100 px-2.5 py-1 text-xs text-slate-600">
                    Estoque: {{ produto.estoque }}
                  </span>

                  <span
                    v-if="produto.variantes?.length"
                    class="rounded-full bg-blue-50 px-2.5 py-1 text-xs font-medium text-blue-700"
                  >
                    {{ produto.variantes.filter(v => v.ativo).length }} capacidades ativas
                  </span>
                </div>
              </div>
            </div>

            <div class="flex shrink-0 gap-2">
              <button
                type="button"
                class="inline-flex items-center gap-2 rounded-lg border border-slate-200 px-4 py-2 text-sm font-medium text-slate-600 transition hover:border-[#045322] hover:text-[#045322]"
                @click="editarProduto(produto)"
              >
                <i class="bi bi-pencil"></i>
                Editar
              </button>

              <button
                type="button"
                class="inline-flex items-center gap-2 rounded-lg border border-red-200 px-4 py-2 text-sm font-medium text-red-600 transition hover:bg-red-50"
                @click="excluirProduto(produto)"
              >
                <i class="bi bi-trash"></i>
                Excluir
              </button>
            </div>
          </article>
        </div>

        <div v-else class="px-6 py-12 text-center">
          <i class="bi bi-search text-4xl text-slate-300"></i>
          <p class="mt-3 font-medium text-slate-700">
            Nenhum produto encontrado.
          </p>
          <p class="mt-1 text-sm text-slate-500">
            Tente alterar os termos da busca ou os filtros selecionados.
          </p>
          <button
            type="button"
            class="mt-4 text-sm font-semibold text-[#045322] hover:underline"
            @click="limparFiltrosProdutos"
          >
            Limpar filtros
          </button>
        </div>
      </section>
    </main>
  </div>
</template>







