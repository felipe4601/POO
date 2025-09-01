using Sistema_Bancario;

namespace SistemaBancario{

    public class ContaCorrente : ContaBancaria{
        public ContaCorrente(string titularRecebido) : base(titularRecebido){
         }

        public override void sacar(double valor)
        {
            double taxa = 2.5;

            if(valor > 0){
                    
            }

        }
 }

}