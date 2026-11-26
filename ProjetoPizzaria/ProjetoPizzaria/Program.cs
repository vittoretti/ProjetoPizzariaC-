using ProjetoPizzaria;
using static ProjetoPizzaria.Produto;

//Lista contendo os Produtos que serão acessados pelo usúario, contendo as informações necessárias para o programa acessar.
List<Produto> cardapio = new List<Produto>
{
    new Produto(1, "Pizza Calabresa", 25.00m, "Ingredientes: Molho de Tomate, Calabresa, Cebola e orégano.", "Grande", Produto.Categoria.Pizza),
    new Produto(2, "Pizza Mussarela", 25.00m, "Ingredientes: Molho de Tomate, Queijo Mussarela, Tomate e orégano. ", "Grande", Produto.Categoria.Pizza),
    new Produto(3, "Pizza Portuguesa", 35.00m, "Ingredientes: Molho de Tomate, Queijo Mussarela, Presunto, Ovo cozido, Cebola, Tomate, Azeitona e orégano.", "Grande", Produto.Categoria.Pizza),
    new Produto(4, "Pizza de Carne Seca", 45.00m, "Ingredientes: Molho de Tomate, Queijo Mussarela, Carne seca desfiada, Requeijão cremoso, Cebola, Azeitona e orégano.", "Grande", Produto.Categoria.Pizza),
    new Produto(5, "Coca Cola 2L", 15.00m, "Garrafa de 2 litros de refrigerante.", "Grande", Produto.Categoria.Bebida),
    new Produto(6, "Coca Cola 350ml", 7.00m, "Lata de 350ml de refrigerante.", "Pequeno", Produto.Categoria.Bebida),
    new Produto(7, "Del Valle Uva 290ml", 5.00m, "Lata de 290ml de suco de uva.", "Pequeno", Produto.Categoria.Bebida),
    new Produto(8, "Guaraná Antarctica 1L", 12.00m, "Garrafa de 1 litro de refrigerante.", "Médio", Produto.Categoria.Bebida)
};

//Lista para armarzenar os produtos que forem inseridos no pedido.
List<ItemPedido> pedido = new List<ItemPedido>();

//Métodos que serão usados para as opções do menu:

//Método para visualizar o cardápio.
static void MostrarCardapio(List<Produto> cardapio)
{
    foreach (Categoria cat in Enum.GetValues(typeof(Categoria)))
    {
        Console.WriteLine($"\n--- {cat.ToString().ToUpper()} ---");

        foreach (Produto p in cardapio.Where(x => x.Cat == cat))
        {
            Console.WriteLine(p);
        }
    }
}
//Método usado para filtrar o cardápio por categoria.
static void MostrarPorCategoria(List<Produto> cardapio)
{
    Console.WriteLine("\n1 - Pizzas");
    Console.WriteLine("2 - Bebidas");
    Console.Write("Escolha a categoria: ");

    if (int.TryParse(Console.ReadLine(), out int escolha)
        && (escolha == 1 || escolha == 2))
    {
        Categoria cat = escolha == 1 ? Categoria.Pizza : Categoria.Bebida;

        Console.WriteLine($"\n--- {cat.ToString().ToUpper()} ---");
        foreach (Produto p in cardapio.Where(x => x.Cat == cat))
        {
            Console.WriteLine(p);
        }
    }
    else
    {
        Console.WriteLine("Categoria inválida.");
    }
}
//Método usado para adicionar produtos ao pedido.
static void AdicionarAoPedido(List<Produto> cardapio, List<ItemPedido> pedido)
{
    MostrarCardapio(cardapio);
    Console.Write("\nDigite o ID do produto: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Entrada inválida.");
        return;
    }

    Produto escolhido = cardapio.FirstOrDefault(p => p.Id == id);

    if (escolhido == null)
    {
        Console.WriteLine("Produto não encontrado.");
        return;
    }

    Console.Write("Quantidade: ");

    if (!int.TryParse(Console.ReadLine(), out int qtd) || qtd <= 0)
    {
        Console.WriteLine("Quantidade inválida.");
        return;
    }

    ItemPedido existente = pedido.FirstOrDefault(i => i.Produto.Id == id);

    if (existente != null)
    {
        existente.Quantidade += qtd;
    }
    else
    {
        pedido.Add(new ItemPedido(escolhido, qtd));
    }

    Console.WriteLine($"{qtd}x {escolhido.Nome} adicionado(s) ao pedido!");
}

//Método usado para visualizar o pedido atual.
static void MostrarPedido(List<ItemPedido> pedido)
{
    Console.WriteLine("\n           _________                                    .___.__    .___                \r\n          /   _____/ ____  __ __      ______   ____   __| _/|__| __| _/____            \r\n  ______  \\_____  \\_/ __ \\|  |  \\     \\____ \\_/ __ \\ / __ | |  |/ __ |/  _ \\    ______ \r\n /_____/  /        \\  ___/|  |  /     |  |_> >  ___// /_/ | |  / /_/ (  <_> )  /_____/ \r\n         /_______  /\\___  >____/      |   __/ \\___  >____ | |__\\____ |\\____/           \r\n                 \\/     \\/            |__|        \\/     \\/         \\/                 ");

    if (pedido.Count == 0)
    {
        Console.WriteLine("Pedido vazio.");
        return;
    }

    for (int i = 0; i < pedido.Count; i++)
    {
        ItemPedido item = pedido[i];
        Console.WriteLine(
            $"{i + 1}. {item.Quantidade}x {item.Produto.Nome} " +
            $"(R$ {item.Produto.Preco:F2}) = R$ {item.Subtotal:F2}");
    }

    Console.WriteLine($"\nTotal: R$ {pedido.Sum(i => i.Subtotal):F2}");
}

//Método usado para remover itens do pedido.
static void RemoverDoPedido(List<ItemPedido> pedido)
{
    MostrarPedido(pedido);
    if (pedido.Count == 0) return;

    Console.Write("\nDigite o número do item: ");

    if (!int.TryParse(Console.ReadLine(), out int posicao)
        || posicao < 1 || posicao > pedido.Count)
    {
        Console.WriteLine("Número inválido.");
        return;
    }

    ItemPedido item = pedido[posicao - 1];

    Console.Write($"Quantas unidades remover (máx. {item.Quantidade})? ");

    if (!int.TryParse(Console.ReadLine(), out int qtd) || qtd <= 0)
    {
        Console.WriteLine("Quantidade inválida.");
        return;
    }

    if (qtd >= item.Quantidade)
    {
        pedido.RemoveAt(posicao - 1);
        Console.WriteLine($"{item.Produto.Nome} removido do pedido.");
    }
    else
    {
        item.Quantidade -= qtd;
        Console.WriteLine($"{qtd} unidade(s) removida(s). Restam {item.Quantidade}.");
    }
}

//Método usado para finalizar o pedido.
static bool FinalizarPedido(List<ItemPedido> pedido, string nomeCliente)
{
    if (pedido.Count == 0)
    {
        Console.WriteLine("\nSeu pedido está vazio. Adicione produtos antes de finalizar.");
        return false;
    }

    Console.WriteLine($"\n--- RESUMO DO PEDIDO DE {nomeCliente.ToUpper()} ---");

    for (int i = 0; i < pedido.Count; i++)
    {
        ItemPedido item = pedido[i];
        Console.WriteLine(
            $"{i + 1}. {item.Quantidade}x {item.Produto.Nome} " +
            $"(R$ {item.Produto.Preco:F2}) = R$ {item.Subtotal:F2}");
    }

    Console.WriteLine($"\nTotal a pagar: R$ {pedido.Sum(i => i.Subtotal):F2}");

    while (true)
    {
        Console.Write("\nConfirmar pedido? (S/N): ");
        string resposta = Console.ReadLine()?.Trim().ToUpper();

        if (resposta == "S")
        {
            Console.WriteLine("\nPedido confirmado! Obrigado pela preferência.");
            pedido.Clear();
            return true;
        }
        else if (resposta == "N")
        {
            Console.WriteLine("\nPedido não confirmado. Você pode continuar editando.");
            return false;
        }
        else
        {
            Console.WriteLine("Resposta inválida. Digite S para sim ou N para não.");
        }
    }
}

Console.WriteLine("__________                               .__            .___      \r\n\\______   \\ ____   _____           ___  _|__| ____    __| _/____  \r\n |    |  _// __ \\ /     \\   ______ \\  \\/ /  |/    \\  / __ |/  _ \\ \r\n |    |   \\  ___/|  Y Y  \\ /_____/  \\   /|  |   |  \\/ /_/ (  <_> )\r\n |______  /\\___  >__|_|  /           \\_/ |__|___|  /\\____ |\\____/ \r\n        \\/     \\/      \\/                        \\/      \\/       ");
Console.WriteLine("Antes de começar a pedir, insira seu nome:");
string nomeCliente = Console.ReadLine();

int opcao;

do
{
    Console.Clear();
    Console.WriteLine("        __________.__                             .__                  \r\n        \\______   \\__|____________________ _______|__|____             \r\n  ______ |     ___/  \\___   /\\___   /\\__  \\\\_  __ \\  \\__  \\     ______ \r\n /_____/ |    |   |  |/    /  /    /  / __ \\|  | \\/  |/ __ \\_  /_____/ \r\n         |____|   |__/_____ \\/_____ \\(____  /__|  |__(____  /          \r\n                           \\/      \\/     \\/              \\/           ");
    Console.WriteLine($"Olá, {nomeCliente}! Escolha a opção que deseja.");
    Console.WriteLine("1 - Ver cardápio completo");
    Console.WriteLine("2 - Ver cardápio por categoria");
    Console.WriteLine("3 - Adicionar produto ao pedido");
    Console.WriteLine("4 - Ver pedido");
    Console.WriteLine("5 - Remover produto do pedido");
    Console.WriteLine("6 - Finalizar pedido");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    //Caso o usuário digite uma letra no lugar de um número, a opção é mudada para um número que retorna ao valor padrão.
    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        opcao = -1;
    }

    switch (opcao)
    {
        case 1: MostrarCardapio(cardapio); break;
        case 2: MostrarPorCategoria(cardapio); break;
        case 3: AdicionarAoPedido(cardapio, pedido); break;
        case 4: MostrarPedido(pedido); break;
        case 5: RemoverDoPedido(pedido); break;
        case 6: FinalizarPedido(pedido, nomeCliente); break;
        case 0: Console.WriteLine("Encerrando..."); break;
        default: Console.WriteLine("Opção inválida."); break;
    }

    if (opcao != 0)
    {
        Console.WriteLine("\nPressione uma tecla para continuar...");
        Console.ReadKey();
    }

} while (opcao != 0);