using System;
using System.Collections.Generic;
using System.Linq;

var fruits = new List<string>();

fruits.Add("🍒");
fruits.Add("🍒");
fruits.Add("🍒");
//fruits.Add("🍍");
//fruits.Add("🍏");
//fruits.Add("🍑");
//fruits.Add("🫐");
//fruits.Add("🥥");
//fruits.Add("🍌");

// 1 - Primeiro Elemento: busca o primeiro elemento da lista, elemento é diferente
// de índice, ou seja, busca o primeiro item da lista nesse caso "acerola".

//Console.WriteLine(fruits.First());
//Console.WriteLine(fruits.FirstOrDefault("nao encontrei"));

// 2 - Verificar se um elemento existe na lista - Any é um tipo booleano que podes inserir uma expressao
//Console.WriteLine(fruits.Any(x => x == "🍒")); //resultado será True pq consta na lista
//Console.WriteLine(fruits.Any(x => x == "😊")); //resultado será False pq nao consta na lista

// 3 - Verificar se todos os elementos são de um tipo apenas, o ALL garante que todos os elementos são iguais.
//Console.WriteLine(fruits.All(x => x == "🍒")); //resultado será False pq existem outras frutas além da cereja. True se fosse somente cereja.
