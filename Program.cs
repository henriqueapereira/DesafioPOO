using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Smartphone iphone = new Iphone("12345", "iPhone 14", "111222333", "256GB");
iphone.Ligar();
iphone.InstalarAplicativo("WhatsApp");

Console.WriteLine();

Smartphone nokia = new Nokia("67890", "Nokia Tijolão", "444555666", "8GB");
nokia.ReceberLigacao();
nokia.InstalarAplicativo("Snake");