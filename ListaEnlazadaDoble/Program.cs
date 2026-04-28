using ListaEnlazadaDoble;


ListaEnlazadaS l = new ListaEnlazadaS();


l.AgregaDosCarros("carro1",1,1.1,"carro2",2,2.2);
l.AgregaDosCarros("carro3", 1, 1.1, "carro4", 2, 2.2);
l.AgregaDosCarros("carro5", 1, 1.1, "carro6", 2, 2.2);




Console.WriteLine();
l.imprimir("Usando 2 veces, agregar 2 Carros");
l.mostrar();
Console.WriteLine("");
l.QuitaPenultimoCarro();

l.mostrar();

//Carro carro = new Carro("hola", 1, 12.0);

//Console.WriteLine(carro);

