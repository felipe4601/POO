using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using


// Banco banco = new Banco();
// int escolha;


// do{
//     Console.WriteLine(" === Sistema Bancario ===");
//     Console.WriteLine("1 - Depositar");
//     Console.WriteLine("2 - Sacar");
//     Console.WriteLine("3 - Criar Conta");
//     Console.WriteLine("4 - Listar Contas");
//     Console.WriteLine("0 - SAIR");
//     escolha = int.Parse(Console.ReadLine());
//     switch(escolha){

//         case 1: 
//             System.Console.WriteLine("Digite o valor do deposito: ");
//             int valor = int.Parse(Console.ReadLine());
//             banco.depositar(valor);
//             break;
//         case 2:
//             banco.sacar();
//             break;
//         case 3:
//             banco.CriarConta();
//             break;
//         case 4: 
//             banco.listar();
//             break;
//         case 0:
//             Console.WriteLine("Saindo....");
//             break;
//         default:
//             Console.WriteLine("Digite novamente.");
//             break;
//     }
    
// }while(escolha != 0);


// Classe Pessoa

Pessoa felipe = new Pessoa("Felipe", 20);

felipe.exibirDados();

felipe.apresentar("Evaristo Camargo");
