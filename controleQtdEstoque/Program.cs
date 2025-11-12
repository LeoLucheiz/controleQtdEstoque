bool resposta;
int opcao;
int quantidade;
int estoqueatual = 0;


Console.WriteLine("Olá, deseja adicionar um produto ao estoque aperte (1) para sim e (2) para não ?");
opcao = Convert.ToInt32(Console.ReadLine());


while (opcao != 2)
{
    Console.WriteLine("Digite a quantidade de item ao estoque.");
    quantidade = Convert.ToInt32(Console.ReadLine());
    estoqueatual += quantidade;

    Console.WriteLine($"Estoque atual: {estoqueatual} \n");
    

    Console.WriteLine("Deseja continuar ?  (1) sim,  (2) não");
    opcao = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine("Sistema encerrado com sucesso");