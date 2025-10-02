string fraseDigitada, fraseComDislalia;

Console.Write("Digite uma frase: ");
fraseDigitada = Console.ReadLine()!;

fraseComDislalia = fraseDigitada.Replace("r", "l");

Console.WriteLine(fraseComDislalia);

