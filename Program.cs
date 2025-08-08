internal class Program
{
    private static void Main(string[] args)
    {
     

        List<string> tarefas = new List<string>();
        tarefas.Add("Lavar a Louça");
        tarefas.Add("Lavar o banheiro");
        tarefas.Add("Tirar o Lixo");
        tarefas.Add("Fazer o almoço");
        tarefas.Add("Dormir");

        tarefas.Insert(2, "PAssar pano na casa");

        tarefas[4] = "Fazer A Janta";

        bool achou = tarefas.Contains("Lavar o banheiro");

        if (achou)
        {
            Console.WriteLine("\nTarefa existe.");
        }
        else
        {
            Console.WriteLine("\nA tarefa não existe");
        }

        tarefas.Remove("Lavar o banheiro");

        foreach (String item in tarefas)
        {
            Console.WriteLine(item);
        }

       
        Dictionary<int, string> agenda = new Dictionary<int, string>();

        agenda.Add(1, "Ana, 14-9990082");
        agenda.Add(2, "Bia, 11-9985522");
        agenda.Add(3, "Carlos, 13-9987650");
        agenda.Add(4, "Daniel, 12-9877657");
        agenda.Add(5, "juca, 16-99008996");

        Console.WriteLine("\n--------------------------------------------------------------");
        foreach (var item in agenda)
        {
            Console.WriteLine($"Chave: {item.Key}, Nome e Numero: {item.Value} Numero");
        }

        Console.WriteLine("\n--------------------------------------------------------------");
        agenda[3] = "Dr.Nefario, 21-99775543";
        foreach (var item in agenda)
        {
            Console.WriteLine($"Chave: {item.Key}, Nome e Numero: {item.Value}");
        }

        Console.WriteLine("\nPesquisando um item na agenda por chave");
        string nome;

        bool NomeNumero = agenda.TryGetValue(5, out nome);

        if (NomeNumero)
        {
            Console.WriteLine($"O valor encontrado para a chave 5 é: {nome}");
        }
        else
        {
            Console.WriteLine("A chave 30 não foi encontrada");
        }

        // Excluindo um item por Chave
        agenda.Remove(1);
        foreach (var item in agenda)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        Queue<string> fila = new Queue<string>();
        fila.Enqueue("João");
        fila.Enqueue("Maria");
        fila.Enqueue("Pedro");
        fila.Enqueue("Ana");

        foreach (string item in fila)
        {
            Console.WriteLine(item);
        }

        string primeiroFila = fila.Dequeue();
        Console.WriteLine($"\n{primeiroFila} é o primeiro, e saiu da fila\n");

        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }

        fila.Enqueue("Carla");
        Console.WriteLine("\n");

        bool encontrou = fila.Contains("Ana");

        if (encontrou)
        {
            Console.WriteLine("Pessoa encontrada na fila!");
        }
        else
        {
            Console.WriteLine("Pessoa não encontrada na fila!");
        }



        Stack<string> Paginas = new Stack<string>();
        Paginas.Push("Página 1");
        Paginas.Push("Página 2");
        Paginas.Push("Página 3");

        foreach (var item in Paginas)
        {
            Console.WriteLine(item);
        }

        string ultimaPagina = Paginas.Pop();
        Console.WriteLine($"\n{ultimaPagina} foi a última página visitada e foi removida do histórico.\n");

        foreach (var pagina in Paginas)
        {
            Console.WriteLine(pagina);
        }

        if (Paginas.Contains("Página 2"))
        {
            Console.WriteLine("\nPágina 2 está no histórico.");
        }
        else
        {
            Console.WriteLine("\nPágina 2 não está no histórico.");
        }
       

    }



}




