// instância de uma classe é a criação de um objeto a partir de uma classe.
// é um obrjeto concreto (materialização( criado a partir do molde (classe) 
namespace Aula_22___Instância_de_classe
{
    internal class Program
    {
        // aplicação começa aqui
        static void Main(string[] args)
        {
            // instanciando(objeto) a classe Cake - new
            Cake strawberryCake = new Cake();

            // setar as informações do bolo 
            strawberryCake.id = 1;
            strawberryCake.name = "Bolo de Morango";
            strawberryCake.description = "Bolo de morango com cobertura de chocolate";
            strawberryCake.value = 29.90m;
            strawberryCake.isFilling = true;

            // mostrar as informações do bolo
            Console.WriteLine("Id: " + strawberryCake.id);
            Console.WriteLine("Nome: " +strawberryCake.name);
            Console.WriteLine("Descrição: " + strawberryCake.description);
            Console.WriteLine("Valor: " + strawberryCake.value);
            Console.WriteLine("É recheado? " + strawberryCake.isFilling);

            // bolo de chocolate 
            Cake chocolateCake = new Cake();

            chocolateCake.id = 2;
            chocolateCake.name = "Bolo de Chocolate";
            chocolateCake.description = "Bolo de chocolate com cobertura de chocolate";
            chocolateCake.value = 39.90m;
            chocolateCake.isFilling = false;

            Console.WriteLine("---------------------------------");
            Console.WriteLine("Id: " + chocolateCake.id);
            Console.WriteLine("Nome: " + chocolateCake.name);
            Console.WriteLine("Descrição: " + chocolateCake.description);
            Console.WriteLine("Valor: " + chocolateCake.value);
            Console.WriteLine("É recheado? " + chocolateCake.isFilling);

            // lista 
            Console.WriteLine("Lista de bolos: ");
            List<Cake> cakeList = new List<Cake>();
            cakeList.Add(strawberryCake);
            cakeList.Add(chocolateCake);

            // visualizar a lista de bolos
            foreach(Cake cake in cakeList)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Id: " + cake.id);
                Console.WriteLine("Nome: " + cake.name);
                Console.WriteLine("Descrição: " + cake.description);
                Console.WriteLine("Valor: " + cake.value);
                Console.WriteLine("É recheado? " + cake.isFilling);
            } 

        }
    }
}
