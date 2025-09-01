namespace POO.Fundamentais{

    public class Pessoa{
        protected string nome;
        protected int idade;    


        public Pessoa(string nomeC, int idadeC){
            nome = nomeC;
            if(idadeC > 0){
                idade = idadeC;
            }
            else{
                 Console.WriteLine("Número inválido para idade.");
            }
            
        }

        public virtual void exibirDados(){
            Console.WriteLine("Nome : " + nome);
            Console.WriteLine("Idade: " + idade);
        }

        
        public virtual void apresentar(string sobrenome){
            Console.WriteLine("Olá " + nome + " " + sobrenome);
        }


    }
}