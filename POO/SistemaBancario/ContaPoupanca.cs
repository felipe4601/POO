using System.Security.Cryptography.X509Certificates;

namespace   Sistema_Bancario{
    public class ContaPoupanca : ContaBancaria{
       


       public ContaPoupanca(string titularRecebido) : base(titularRecebido){
         }
            public override void depositar(double valor){
                double bonus = valor * 0.01;
                base.depositar(valor + bonus);
                Console.WriteLine("");
            
        }
    }
}
   

  