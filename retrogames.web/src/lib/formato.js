const formatadorPreco = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
})

export function formatarPreco(valor) {
  const preco = Number(valor)
  return Number.isFinite(preco) ? formatadorPreco.format(preco) : 'Preço indisponível'
}
