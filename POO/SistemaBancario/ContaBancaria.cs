using Sistema_Bancario;
namespace Sistema_Bancario
{
    public class ContaBancaria : InterfaceConta
    {
        private double saldo;
        public string titular;
        public static int proximoNumero = 0;
        public int numeroConta;


        // Método construtor
        public ContaBancaria(string titularRecebido)
        {
            titular = titularRecebido;

            numeroConta = ++proximoNumero;
            saldo = 0;
        }
        public virtual void depositar(double valor)
        {
            saldo += valor;
            Console.WriteLine("Deposito de: " + valor );
        }
        public virtual void sacar(double valor)
        {
            if(saldo < valor)
            {
                Console.WriteLine("Saldo insuficiente para sacar");
            }
            else
            {
                Console.WriteLine("Saque de: " + valor );
                saldo -= valor;
            }
        }
        public void consultarSaldo()
        {
            Console.WriteLine("Conta  : " + numeroConta + " | \n" +
                              "Titular: " + titular     + " | \n" + 
                              "Saldo  : " + saldo       + " | \n");  
        }
    }
}


