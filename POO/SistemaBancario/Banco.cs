using System.Security.Cryptography.X509Certificates;
using Sistema_Bancario;

namespace SistemaBancario{
    public class Banco{
        private double saldo;
        private List<ContaBancaria> contas = new List<ContaBancaria>();
   
     
    private ContaBancaria buscarConta(int numeroContaDigitado){
        return contas.Find(conta => conta.numeroConta == numeroContaDigitado);
    }

    public virtual void depositar(double valor)
        {
            saldo += valor;
            Console.WriteLine("Deposito de: " + valor );
        }

    public void CriarConta(){
        Console.WriteLine("Digite o nome do titular da conta: ");
        string titular = Console.ReadLine();

        Console.WriteLine("Escolha o tipo de conta: \n" +
        "1 - Poupança\n" + 
        "2 - Corrente");
        int escolha = int.Parse(Console.ReadLine());
    }

    public void sacar(){
        Console.Write("Digite o número da conta: ");
        int numeroContaDigitado = int.Parse(Console.ReadLine());

        ContaBancaria contaBuscada = buscarConta (numeroContaDigitado);
        if(contaBuscada != null){
            Console.Write("Digite o valor do saque: ");
            double valor = double.Parse(Console.ReadLine());
            contaBuscada.sacar(valor);
        }
        else{
            Console.WriteLine("Conta não encontrada.");
        }
 }

        public void listar(){
            if(contas.Count > 0){
                foreach(var conta in contas){
                    conta.consultarSaldo();
                }
            }
            else {
                Console.WriteLine("Nenhuma Conta cadastrada");
            }
        }
    }    
    
 }
  