//Screen Sound

using System.ComponentModel;
using System.Runtime.InteropServices.Marshalling;

Dictionary<string, List<int>> bandsRegistered = new Dictionary<string, List<int>>();

//Mostrar Opções do Menu e Computar as funções de acordo com as opções.
void showMainMenu()
{
    Console.WriteLine(
@"
█▀ █▀▀ █▀█ █▀▀ █▀▀ █▄░█   █▀ █▀█ █░█ █▄░█ █▀▄
▄█ █▄▄ █▀▄ ██▄ ██▄ █░▀█   ▄█ █▄█ █▄█ █░▀█ █▄▀");

    Console.WriteLine(
    "\nBoas vindas ao Screen Sound");

    Console.WriteLine(
    "\nDigite 1 para registrar uma banda");

    Console.WriteLine(
    "Digite 2 para mostrar todas as bandas");

    Console.WriteLine(
    "Digite 3 para avaliar uma banda");

    Console.WriteLine(
    "Digite 4 para exibir a média de uma banda");

    Console.WriteLine(
    "Digite -1 para sair");

    Console.WriteLine(
    "\nDigite sua opção: ");

    string chooseOption = Console.ReadLine()!;
    if (int.TryParse(chooseOption, out _))
    {
        int chooseOptionInt = int.Parse(chooseOption);

        switch (chooseOptionInt)
        {
            case 1: titlesFunction("Registre sua banda!"); registerBand(); break;

            case 2: titlesFunction("Bandas Registradas:"); showAllBands(); backToMenu(); break;

            case 3: titlesFunction("Avalie a média da sua Banda!"); rateBand(); break;

            case 4: titlesFunction("Veja a média da sua Banda!"); showBandAverage(); break;

            case -1: Console.WriteLine("Bye,bye,bye ♪"); break;

            default: titlesFunction("Opção Inválida!"); break;
        }
    }
    else
    {
        Console.WriteLine("Digite apenas números!");
    }
}

//Função para registrar as bandas que o usuário digita e adicioná-las na lista.
void registerBand()
{
    bool registerMore = true;

    while (registerMore == true)
    {
        Console.WriteLine("Digite a Banda que deseja registrar!");
        string? registeredBand = Console.ReadLine()?.ToLower();
        if (!string.IsNullOrEmpty(registeredBand) && !bandsRegistered.ContainsKey(registeredBand))
        {
            string formattedBandName = char.ToUpper(registeredBand[0]) + registeredBand.Substring(1).ToLower();
            bandsRegistered.Add(registeredBand, new List<int>());
            Console.WriteLine($"A banda {registeredBand} foi registrada com sucesso!");
            Console.WriteLine("\nGostaria de registrar mais bandas? y / n");

            string? registerMoreConfirm = Console.ReadLine()?.ToLower(); ;
            if (registerMoreConfirm == "y")
            {
                registerMore = true;
            }
            else if (registerMoreConfirm == "n")
            {
                registerMore = false;
            }
            else
            {
                Console.WriteLine("\nEntrada Inválida! Voltando ao Menu...");
                registerMore = false;
            }
        }
    }
    backToMenu();
}

//Mostrar opções armazenadas na lista de bandas do usuário.
void showAllBands()
{
    foreach (string band in bandsRegistered.Keys)
    {
        // Converte o primeiro caractere para maiúsculo e o restante para minúsculo.
        string formattedBandName = char.ToUpper(band[0]) + band.Substring(1).ToLower();
        Console.WriteLine($"Banda Registrada: {formattedBandName} \n");
    }
}

//Função indagar a volta ao menu para o Usuário e caso ele deseje, volte.
void backToMenu()
{
    Console.WriteLine("Deseja voltar ao menu? y/n");
    string? registerMoreConfirm = Console.ReadLine()?.ToLower(); ;
    if (registerMoreConfirm == "y")
    {
        Console.WriteLine("\nVoltando ao Menu...");
        Thread.Sleep(1000);
        showMainMenu();
    }
    else if (registerMoreConfirm == "n")
    {
        Console.WriteLine("Vai ficar olhando pro nada aí!");
        Console.WriteLine("Encerrando...");
    }
    else
    {
        Console.WriteLine("Entrada Inválida! Encerrando...");
    }
}

//Função para avaliar bandas registradas no Dicionário, basicamente adiciona valores à banda.
void rateBand()
{
    Console.WriteLine("Qual das bandas você gostaria de avaliar?");
    showAllBands();
    string? band = Console.ReadLine()?.ToLower(); ;
    if (!string.IsNullOrEmpty(band))
    {
        if (bandsRegistered.ContainsKey(band))
        {
            Console.WriteLine($"Qual nota você gostaria de atribuir a Banda: {band} ?");
            string? bandRateResponse = Console.ReadLine()?.ToLower(); ;
            int rating;
            while (!int.TryParse(bandRateResponse, out rating))
            {
                Console.WriteLine("Por favor, insira um número válido para a nota:");
                bandRateResponse = Console.ReadLine()?.ToLower(); ;
            }
            bandsRegistered[band].Add(rating);
            Console.WriteLine($"Você atribuiu a nota {rating} à banda {band}.");
            backToMenu();
        }
        else
        {
            Console.WriteLine($"Esta Banda não está registrada!");
            backToMenu();
        }
    }
}

//Calcula a média dos valores atribuídos a uma banda e retorna.
void showBandAverage()
{
    Console.WriteLine("Qual das bandas você gostaria de visualizar a média?");
    showAllBands();
    string? band = Console.ReadLine()?.ToLower(); ;
    if (!string.IsNullOrEmpty(band))
    {
        if (bandsRegistered.ContainsKey(band))
        {
            List<int> ratings = bandsRegistered[band]; // Acessa a lista de notas associada à banda.
            if (ratings.Count > 0)
            {
                double average = 0;
                foreach (int rating in ratings)
                {
                    average += rating;
                }
                average = average / ratings.Count;
                Console.WriteLine($"A média da {band} é de: " + average);
                backToMenu();
            }
        }
        else
        {
            Console.WriteLine("Média 0");
            backToMenu();
        }
    }
}

//Função para fazer títulos personalizados, com asteriscos do tamanho da palavra.
void titlesFunction(string title)
{
    int wordSize = title.Length;
    string asterisk = string.Empty.PadLeft(wordSize, '*');
    Console.WriteLine(asterisk);
    Console.WriteLine(title);
    Console.WriteLine(asterisk);

}

//Executar o menu sempre ao iniciar.
showMainMenu();



