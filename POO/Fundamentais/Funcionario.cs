


namespace POO.Fundamentais{
    public class Funcionario : Pessoa{
        protected double salario;

        public Funcionario(string nome, int idade, double salarioC) : base(nome, idade) {
            salario = salarioC;
        }


        public override void apresentar(string sobrenome)
        {
            base.apresentar(sobrenome);
        }

    }
}