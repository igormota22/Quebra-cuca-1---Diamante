int tamanhoDiamante = 7;

//parte superior do diamante

for (int i = 1; i <= tamanhoDiamante; i += 2)
{
    int numEspacos = (tamanhoDiamante - i) / 2;
    int quantidadeX = i;

    for (int contador = 0; contador < numEspacos; contador++)
    {
        System.Console.Write(" ");
    }
    for (int j = 0; j < quantidadeX; j++)
    {
        System.Console.Write("X");

    }
    System.Console.WriteLine();

}

// parte inferior do diamante

for (int i = tamanhoDiamante - 2; i >= 1; i -= 2)
{
    int numEspacos = (tamanhoDiamante - i) / 2;
    int quantidadeX = i;

    for (int contador = 0; contador < numEspacos; contador++)
    {
        System.Console.Write(" ");
    }
    for (int j = 0; j < quantidadeX; j++)
    {
        System.Console.Write("X");

    }
    System.Console.WriteLine();
}


