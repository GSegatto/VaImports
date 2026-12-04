import {
  createRouter,
  createWebHistory,
} from 'vue-router'

import HomeView from '../views/HomeView.vue'
import CatalogoView from '../views/CatalogoView.vue'
import ProdutoDetalheView from '../views/ProdutoDetalheView.vue'
import LoginView from '../views/LoginView.vue'
import CadastroView from '../views/CadastroView.vue'
import CarrinhoView from '../views/CarrinhoView.vue'
import EnderecoView from '../views/EnderecoView.vue'
import PagamentoView from '../views/PagamentoView.vue'
import PedidoConfirmadoView from '../views/PedidoConfirmadoView.vue'
import PedidosView from '../views/PedidosView.vue'
import CuponsView from '../views/CuponsView.vue'
import AdminProdutosView from '../views/AdminProdutosView.vue'
import AdminDashboardView from '../views/AdminDashboardView.vue'
import AdminClientesView from '../views/AdminClientesView.vue'

import { useAuthStore } from '../stores/authStore'

const router = createRouter({
  history: createWebHistory(
    import.meta.env.BASE_URL
  ),

  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/catalogo',
      name: 'catalogo',
      component: CatalogoView,
    },
    {
      path: '/produto/:id',
      name: 'produto-detalhe',
      component: ProdutoDetalheView,
    },
    {
      path: '/login',
      name: 'login',
      component: LoginView,
    },
    {
      path: '/cadastro',
      name: 'cadastro',
      component: CadastroView,
    },
    {
      path: '/carrinho',
      name: 'carrinho',
      component: CarrinhoView,
    },
    {
      path: '/enderecos',
      name: 'enderecos',
      component: EnderecoView,
      meta: {
        requerAutenticacao: true,
      },
    },
    {
      path: '/pagamento',
      name: 'pagamento',
      component: PagamentoView,
      meta: {
        requerAutenticacao: true,
      },
    },
    {
      path: '/pedido-confirmado',
      name: 'pedido-confirmado',
      component: PedidoConfirmadoView,
    },
    {
      path: '/pedidos',
      name: 'pedidos',
      component: PedidosView,
    },
    {
      path: '/admin',
      name: 'admin-dashboard',
      component: AdminDashboardView,
      meta: {
        requerAdministrador: true,
      },
    },
    {
      path: '/admin/cupons',
      name: 'admin-cupons',
      component: CuponsView,
      meta: {
        requerAdministrador: true,
      },
    },
    {
      path: '/admin/produtos',
      name: 'admin-produtos',
      component: AdminProdutosView,
      meta: {
        requerAdministrador: true,
      },
    },
    {
      path: '/admin/clientes',
      name: 'admin-clientes',
      component: AdminClientesView,
      meta: {
        requerAdministrador: true,
      },
    },
  ],
})

router.beforeEach(to => {
  const authStore = useAuthStore()

  const tinhaToken = !!authStore.token
  const sessaoValida = tinhaToken
    ? authStore.verificarSessao()
    : false

  const sessaoExpirada =
    tinhaToken && !sessaoValida

  if (
    to.meta.requerAutenticacao &&
    !authStore.autenticado
  ) {
    return {
      name: 'login',
      query: {
        redirect: to.fullPath,
        ...(sessaoExpirada
          ? { motivo: 'sessao-expirada' }
          : {}),
      },
    }
  }

  if (
    to.meta.requerAdministrador &&
    !authStore.administrador
  ) {
    if (!authStore.autenticado) {
      return {
        name: 'login',
        query: {
          redirect: to.fullPath,
          ...(sessaoExpirada
            ? { motivo: 'sessao-expirada' }
            : {}),
        },
      }
    }

    return {
      name: 'home',
    }
  }

  return true
})

export default router