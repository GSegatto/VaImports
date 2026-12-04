
<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import ProdutoCard from '../components/ProdutoCard.vue'
import { useProdutoStore } from '../stores/produtoStore'
import { useModalStore } from '../stores/modalStore'

// Logo
import logoVa2 from '../assets/img/logo/logo-va2.png'

// Imagens do banner
import bannerPrincipal from '../assets/img/banners/banner-principal.png'

// Imagens das categorias
import imagemIphone from '../assets/img/categorias/iphone.png'
import imagemMacbook from '../assets/img/categorias/macbook.png'
import imagemIpad from '../assets/img/categorias/ipad.png'
import imagemAppleWatch from '../assets/img/categorias/apple-watch.png'
import imagemAirpods from '../assets/img/categorias/airpods-acessorios.png'

// Imagens da Curadoria VA
import curadoria01 from '../assets/img/curadoria/curadoria-01.jpg'
import curadoria02 from '../assets/img/curadoria/curadoria-02.jpg'
import curadoria03 from '../assets/img/curadoria/curadoria-03.jpg'
import curadoria04 from '../assets/img/curadoria/curadoria-04.jpg'
import curadoria05 from '../assets/img/curadoria/curadoria-05.jpg'
import curadoria06 from '../assets/img/curadoria/curadoria-06.jpg'
import curadoria07 from '../assets/img/curadoria/curadoria-07.jpg'
import curadoria08 from '../assets/img/curadoria/curadoria-08.jpg'
import curadoria09 from '../assets/img/curadoria/curadoria-09.jpg'

// Imagens dos feedbacks
import feedback01 from '../assets/img/feedbacks/feedback-01.jpg'
import feedback02 from '../assets/img/feedbacks/feedback-02.jpg'
import feedback03 from '../assets/img/feedbacks/feedback-03.jpg'
import feedback04 from '../assets/img/feedbacks/feedback-04.jpg'
import feedback05 from '../assets/img/feedbacks/feedback-05.jpg'
import feedback06 from '../assets/img/feedbacks/feedback-06.jpg'

// Imagens do background
import backgroundFeedback from '../assets/img/background/background.png'

// Imagem do Instagram
import instagramPerfil from '../assets/img/instagram/instagram-perfil.png'

const produtoStore = useProdutoStore()
const modalStore = useModalStore()
const router = useRouter()

const falhaCarregamento = ref(false)

const categoriaSelecionada = ref<string | null>(null)

// Categorias e suas respectivas imagens
const categorias = [
  { nome: 'iPhone', identificador: 'iPhone', imagem: imagemIphone },
  { nome: 'MacBook', identificador: 'MacBook', imagem: imagemMacbook },
  { nome: 'iPad', identificador: 'iPad', imagem: imagemIpad },
  { nome: 'Apple Watch', identificador: 'Apple Watch', imagem: imagemAppleWatch },
  { nome: 'AirPods e Acessórios', identificador: 'AirPods', imagem: imagemAirpods },
]

// Fotografias da Curadoria VA
const imagensCuradoria = [
  curadoria01,
  curadoria02,
  curadoria03,
  curadoria04,
  curadoria05,
  curadoria06,
  curadoria07,
  curadoria08,
  curadoria09,
]

// Prints dos feedbacks
const imagensFeedbacks = [
  feedback01,
  feedback02,
  feedback03,
  feedback04,
  feedback05,
  feedback06,
]

// Filtra os produtos ativos pela categoria selecionada.
const produtosExibidos = computed(() => {
  const destaques = produtoStore.produtosAtivos.filter(
    produto => produto.destaque
  )

  if (!categoriaSelecionada.value) {
    return destaques
  }

  return destaques.filter(produto =>
    produto.categoriaNome
      .toLowerCase()
      .includes(categoriaSelecionada.value!.toLowerCase())
  )
})

// Seleciona ou remove o filtro de categoria.
function selecionarCategoria(categoria: string) {
  router.push({
    path: '/catalogo',
    query: { categoria },
  })
}

async function carregarProdutos() {
  falhaCarregamento.value = false

  await produtoStore.carregarProdutos()

  if (produtoStore.erro) {
    falhaCarregamento.value = true

    modalStore.alerta(
      produtoStore.erro,
      'erro',
      'Erro ao carregar produtos'
    )
  }
}

onMounted(async () => {
  await carregarProdutos()
})</script>

<template>
  <div class="min-h-screen bg-white">
    <AppHeader />

    <main>

      <!-- Banner principal -->
      <section
        class="relative flex min-h-[680px] items-center justify-center overflow-hidden bg-slate-950 bg-cover bg-center px-6 py-24 text-center"
        :style="{ backgroundImage: `url(${bannerPrincipal})` }"
      >
        <!-- Sobreposição para melhorar a leitura -->
        <div class="absolute inset-0 bg-black/55"></div>

        <!-- Conteúdo -->
        <div class="relative z-10 mx-auto max-w-4xl">
          <span class="inline-block rounded-full border border-white/20 bg-white/10 px-5 py-2 text-sm font-semibold tracking-wide text-white">
            Produtos Apple novos e lacrados
          </span>

          <h1 class="mt-8 text-4xl font-bold leading-tight tracking-tight text-white sm:text-5xl lg:text-6xl">
            Seu próximo Apple, com preço justo e atendimento de amigo.
          </h1>

          <p class="mx-auto mt-7 max-w-2xl text-base leading-relaxed text-slate-200 sm:text-lg">
            Veja os preços no catálogo, escolha o modelo e finalize pelo site
            ou pelo WhatsApp. Atendimento personalizado, do começo ao fim.
          </p>

          <!-- Botões -->
          <div class="mt-10 flex flex-col items-center justify-center gap-4 sm:flex-row">
            <RouterLink
                to="/catalogo"
                class="w-full rounded-lg bg-white px-8 py-4 text-sm font-bold !text-black transition hover:bg-slate-100 sm:w-auto"
            >
                Ver catálogo
                <i class="bi bi-arrow-right ml-2"></i>
            </RouterLink>

            <a
              href="https://wa.me/message/KYFZW75DRR2BB1"
              target="_blank"
              rel="noopener noreferrer"
              class="w-full rounded-lg bg-[#045322] px-8 py-4 text-sm font-bold !text-white transition hover:bg-[#06652a] sm:w-auto"
            >
              <i class="bi bi-whatsapp mr-2"></i>
              Chamar no WhatsApp
            </a>
          </div>
        </div>
      </section>

      <!-- Categorias -->
      <section class="bg-white py-16">
        <div class="mx-auto max-w-7xl px-6">

          <div class="mb-8">
            <span class="text-sm font-semibold uppercase tracking-widest text-[#045322]">
              Explore nossas categorias
            </span>

            <h2 class="mt-2 text-3xl font-bold text-slate-900">
              Encontre seu próximo Apple
            </h2>
          </div>

          <div class="grid grid-cols-2 gap-4 md:grid-cols-3 lg:grid-cols-5">
            <button
              v-for="categoria in categorias"
              :key="categoria.identificador"
              type="button"
              class="group relative flex min-h-[190px] items-center justify-center overflow-hidden rounded-xl bg-slate-200 p-5 text-center transition duration-300 hover:-translate-y-1 hover:shadow-lg"
              :class="
                categoriaSelecionada === categoria.identificador
                  ? 'ring-2 ring-[#045322] ring-offset-2'
                  : ''
              "
              :style="{
                backgroundImage: `url(${categoria.imagem})`,
                backgroundSize: 'cover',
                backgroundPosition: 'center',
              }"
              @click="selecionarCategoria(categoria.identificador)"
            >
              <!-- Sobreposição para contraste -->
              <div class="absolute inset-0 bg-black/35 transition group-hover:bg-black/45"></div>

              <span class="relative z-10 max-w-[150px] text-center text-base font-bold leading-tight text-white sm:text-lg">
                    {{ categoria.nome }}
              </span>

              <i class="bi bi-arrow-up-right absolute right-4 top-4 z-10 text-xl text-white opacity-0 transition group-hover:opacity-100"></i>
            </button>
          </div>

          
        </div>
      </section>

      <!-- Como comprar -->
      <section id="como-comprar" class="bg-[#045322]/5 py-20">
        <div class="mx-auto max-w-7xl px-6">

          <div class="mx-auto max-w-3xl text-center">
            <span class="text-sm font-semibold uppercase tracking-[0.2em] text-[#045322]">
              Simples e sem complicação
            </span>

            <h2 class="mt-4 text-3xl font-bold tracking-tight text-slate-900 sm:text-4xl">
              Comprar na VA é fácil.
            </h2>

          </div>

          <div class="mt-12 grid grid-cols-1 gap-6 md:grid-cols-3">

            <!-- Passo 1 -->
            <div class="rounded-2xl border border-slate-200 bg-white p-8 text-center transition hover:-translate-y-1 hover:shadow-lg">
              <div class="mx-auto flex h-16 w-16 items-center justify-center rounded-2xl bg-[#045322]/10 text-3xl text-[#045322]">
                <i class="bi bi-search"></i>
              </div>

              <span class="mt-6 block text-sm font-bold uppercase tracking-widest text-[#045322]">
                Passo 01
              </span>

              <h3 class="mt-3 text-xl font-bold text-slate-900">
                Escolha seu produto
              </h3>

              <p class="mt-3 text-sm leading-relaxed text-slate-500">
                Explore nosso catálogo, confira os modelos disponíveis
                e encontre o Apple ideal para você.
              </p>
            </div>

            <!-- Passo 2 -->
            <div class="rounded-2xl border border-slate-200 bg-white p-8 text-center transition hover:-translate-y-1 hover:shadow-lg">
              <div class="mx-auto flex h-16 w-16 items-center justify-center rounded-2xl bg-[#045322]/10 text-3xl text-[#045322]">
                <i class="bi bi-chat-dots"></i>
              </div>

              <span class="mt-6 block text-sm font-bold uppercase tracking-widest text-[#045322]">
                Passo 02
              </span>

              <h3 class="mt-3 text-xl font-bold text-slate-900">
                Converse com a gente
              </h3>

              <p class="mt-3 text-sm leading-relaxed text-slate-500">
                Tire suas dúvidas, consulte as condições e receba
                atendimento personalizado.
              </p>
            </div>

            <!-- Passo 3 -->
            <div class="rounded-2xl border border-slate-200 bg-white p-8 text-center transition hover:-translate-y-1 hover:shadow-lg">
              <div class="mx-auto flex h-16 w-16 items-center justify-center rounded-2xl bg-[#045322]/10 text-3xl text-[#045322]">
                <i class="bi bi-box-seam"></i>
              </div>

              <span class="mt-6 block text-sm font-bold uppercase tracking-widest text-[#045322]">
                Passo 03
              </span>

              <h3 class="mt-3 text-xl font-bold text-slate-900">
                Receba seu Apple
              </h3>

              <p class="mt-3 text-sm leading-relaxed text-slate-500">
                Depois de finalizar seu pedido, preparamos tudo com
                cuidado para chegar até você.
              </p>
            </div>

          </div>
        </div>
      </section>

      <!-- Catálogo de produtos -->
      <section id="catalogo" class="bg-slate-50 py-20">
        <div class="mx-auto max-w-7xl px-6">

          <div class="mb-10 text-center">
            <span class="text-sm font-semibold uppercase tracking-widest text-[#045322]">
              Nossa seleção
            </span>

            <h2 class="mt-2 text-3xl font-bold text-slate-900">
              Produtos em destaque
            </h2>

            <p v-if="categoriaSelecionada" class="mt-2 text-sm text-[#045322]">
              Categoria selecionada: {{ categoriaSelecionada }}

              <button
                class="ml-2 font-semibold underline"
                @click="categoriaSelecionada = null"
              >
                Limpar filtro
              </button>
            </p>

            <p class="mt-3 text-slate-500">
              Confira os produtos disponíveis na VaImports.
            </p>
          </div>

          <!-- Carregamento -->
          <div
            v-if="produtoStore.carregando"
            class="py-16 text-center text-slate-500"
          >
            <i class="bi bi-arrow-repeat animate-spin text-3xl"></i>
            <p class="mt-3">Carregando produtos...</p>
          </div>

          <!-- Erro -->
          <div
            v-else-if="falhaCarregamento"
            class="rounded-xl border border-red-200 bg-red-50 p-6 text-center"
          >
            <i class="bi bi-exclamation-circle text-2xl text-red-500"></i>

            <p class="mt-2 font-medium text-red-700">
              Não foi possível carregar os produtos. Tente novamente.
            </p>

            <button
              class="mt-4 rounded-lg bg-[#045322] px-5 py-2 text-sm font-semibold text-white transition hover:bg-[#033d19]"
              @click="carregarProdutos()"
            >
              Tentar novamente
            </button>
          </div>

          <!-- Produtos -->
          <div
            v-else-if="produtosExibidos.length > 0"
            class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4"
          >
            <ProdutoCard
              v-for="produto in produtosExibidos"
              :key="produto.id"
              :produto="produto"
            />
          </div>

          <!-- Lista vazia -->
          <div v-else class="py-16 text-center text-slate-500">
            <i class="bi bi-box-seam text-4xl"></i>
            <p class="mt-3">
              Nenhum produto disponível nesta categoria.
            </p>
          </div>

        </div>
      </section>

      <!-- Curadoria VA -->
      <section id="curadoria" class="overflow-hidden bg-white py-24">
        <div class="mx-auto max-w-7xl px-6">

          <div class="max-w-3xl text-left">
            <span class="text-sm font-semibold uppercase tracking-[0.2em] text-[#045322]">
              Curadoria VA * FOTOS REAIS DOS NOSSOS PRODUTOS
            </span>

            <h2 class="mt-4 text-3xl font-bold leading-tight tracking-tight text-slate-900 sm:whitespace-nowrap sm:text-4xl">
                Embalado com cuidado antes de chegar até você
            </h2>

            <p class="mt-5 text-base leading-relaxed text-slate-500 sm:text-lg">
              A gente confere cada produto, embala com carinho e coloca um mimo
              da VA na caixa. 
            </p>
          </div>

          <!-- Galeria de imagens -->
          <div class="mt-12">
            <div class="flex snap-x snap-mandatory gap-5 overflow-x-auto pb-6">
              <div
                v-for="(imagem, indice) in imagensCuradoria"
                :key="indice"
                class="group h-[420px] min-w-[290px] snap-start overflow-hidden rounded-2xl bg-slate-100 sm:h-[500px] sm:min-w-[360px]"
              >
                <img
                  :src="imagem"
                  :alt="`Curadoria VA - fotografia ${indice + 1}`"
                  class="h-full w-full object-cover transition duration-500 group-hover:scale-105"
                  loading="lazy"
                />
              </div>
            </div>

            <p class="mt-2 text-center text-xs text-slate-400">
              Deslize para o lado e conheça um pouco dos nossos cuidados.
            </p>
          </div>

        </div>
      </section>

      <!-- Feedbacks -->
      <section
        id="feedbacks"
        class="relative overflow-hidden bg-cover bg-center py-24"
        :style="{ backgroundImage: `url(${backgroundFeedback})` }"
     >
          <!-- Sobreposição para melhorar a leitura -->
        <div class="absolute inset-0 bg-black/40"></div>

        <div class="relative z-10 mx-auto max-w-7xl px-6">

          <div class="mx-auto max-w-3xl text-center">
            <span class="text-sm font-semibold uppercase tracking-[0.2em] text-white">
              Quem compra, recomenda
            </span>

            <h2 class="mt-4 text-3xl font-bold tracking-tight text-white sm:text-4xl">
              A confiança de quem já comprou
            </h2>

            <p class="mt-5 text-base leading-relaxed text-white sm:text-lg">
              Cada pedido representa uma história. Confira alguns registros
              de quem já escolheu a VaImports.
            </p>
          </div>

          <!-- Galeria de feedbacks -->
          <div class="mt-14 grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
            <div
              v-for="(imagem, indice) in imagensFeedbacks"
              :key="indice"
              class="overflow-hidden rounded-2xl border border-slate-200 bg-white p-3 shadow-sm transition hover:-translate-y-1 hover:shadow-md"
            >
              <img
                :src="imagem"
                :alt="`Feedback de cliente ${indice + 1}`"
                class="h-72 w-full rounded-xl object-contain"
                loading="lazy"
              />
            </div>
          </div>

        </div>
      </section>

      <!-- Contato -->
      <section id="contato" class="bg-white py-24">
        <div class="mx-auto grid max-w-7xl items-center gap-12 px-6 md:grid-cols-2 md:gap-16">

          <!-- Imagem do Instagram -->
          <div class="overflow-hidden rounded-2xl">
            <img
              :src="instagramPerfil"
              alt="Perfil da VaImports no Instagram"
              class="mx-auto max-h-[520px] w-full object-contain"
              loading="lazy"
            />
          </div>

          <!-- Texto -->
          <div>
            <span class="text-sm font-semibold uppercase tracking-[0.2em] text-[#045322]">
              Acompanhe a VaImports
            </span>

            <h2 class="mt-4 text-3xl font-bold tracking-tight text-slate-900 sm:text-4xl">
              Siga a gente no Instagram!
            </h2>

            <p class="mt-5 text-base leading-relaxed text-slate-500 sm:text-lg">
              Fique por dentro das novidades, confira nossos produtos,
              acompanhe cada detalhe da experiência VaImports.
              Siga nosso perfil e faça parte da nossa comunidade!
            </p>

            <a
              href="https://instagram.com/ovictoramaro"
              target="_blank"
              rel="noopener noreferrer"
              class="mt-8 inline-flex items-center gap-3 rounded-lg bg-[#045322] px-7 py-4 text-sm !text-white transition hover:bg-[#06652a]"
            >
              <i class="bi bi-instagram text-lg"></i>
              Conhecer nosso Instagram
            </a>
          </div>

        </div>
      </section>

    </main>

    <!-- Rodapé -->
    <footer class="bg-black text-white">
      <div class="mx-auto max-w-7xl px-6 py-14">

        <div class="grid gap-10 sm:grid-cols-2 lg:grid-cols-3">

          <!-- Identidade da loja -->
          <div>
            <RouterLink to="/" class="inline-flex items-center gap-3">
              <img
                :src="logoVa2"
                alt="Logo VA Imports"
                class="h-22 w-auto object-contain"
              />
            </RouterLink>

            <p class="mt-5 max-w-xs text-sm leading-relaxed text-slate-400">
              Revenda de produtos Apple novos e lacrados.<br>
              São Paulo - SP
            </p>
          </div>

          <!-- Contatos -->
          <div>
            <h3 class="text-base font-bold">
              Fale com a gente
            </h3>

            <div class="mt-5 flex flex-col gap-4 text-sm text-slate-400">

              <a
                href="https://wa.me/message/KYFZW75DRR2BB1"
                target="_blank"
                rel="noopener noreferrer"
                class="flex items-center gap-3 transition hover:text-white"
              >
                <i class="bi bi-whatsapp text-lg"></i>
                <span>WhatsApp · Chamar agora</span>
              </a>

              <a
                href="https://instagram.com/ovictoramaro"
                target="_blank"
                rel="noopener noreferrer"
                class="flex items-center gap-3 transition hover:text-white"
              >
                <i class="bi bi-instagram text-lg"></i>
                <span>Instagram · @ovictoramaro</span>
              </a>

            </div>
          </div>

          <!-- Atendimento -->
          <div>
            <h3 class="text-base font-bold">
              Atendimento
            </h3>

            <p class="mt-5 flex items-center gap-3 text-sm text-slate-400">
              <i class="bi bi-clock text-lg"></i>
              Das 9h às 22h
            </p>
          </div>

        </div>

        <!-- Aviso legal -->
        <div class="mt-12 border-t border-white/10 pt-6">
          <p class="text-center text-xs leading-relaxed text-slate-500">
            © 2026 VA Imports. Apple, iPhone, iPad, MacBook e Apple Watch são
            marcas da Apple Inc. A VA Imports é uma revenda independente.
          </p>
        </div>

      </div>
    </footer>

  </div>
</template>
