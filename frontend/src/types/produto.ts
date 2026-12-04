export interface VarianteProduto {
  id: number
  nome: string
  preco: number
  estoque: number
  ativo: boolean
}

export interface ImagemProduto {
  id: number | null
  imagemUrl: string
  ordem: number
}

export interface Produto {
  id: number
  nome: string
  descricao: string
  preco: number
  estoque: number
  peso: number
  altura: number
  largura: number
  comprimento: number
  imagemUrl: string | null
  ativo: boolean
  destaque: boolean
  dataCriacao: string
  dataModificacao: string | null
  categoriaId: number
  categoriaNome: string
  variantes?: VarianteProduto[]
  imagens?: ImagemProduto[]
}
