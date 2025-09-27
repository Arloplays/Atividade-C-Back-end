using System; 

namespace Atividade
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Informar Nome");
            string nome = Console.ReadLine();
            Console.WriteLine("Informar Endereço");
            string endereco = Console.ReadLine();

            Console.WriteLine("Pessoa Física(f) ou Jurídica(j)");
            string tipo = Console.ReadLine();

            if (tipo == "f")
            {
                PessoaFisica pf = new PessoaFisica();

                pf.Nome = nome;
                pf.Endereco = endereco;

                Console.WriteLine("Informar CPF");
                pf.Cpf = Console.ReadLine();
                Console.WriteLine("Informar RG");
                pf.Rg = Console.ReadLine();

                Console.WriteLine("Informar Valor de Compra");
                pf.Valor = float.Parse(Console.ReadLine());

                pf.PagarImposto(pf.Valor);

                Console.WriteLine("Nome: " + pf.Nome);
                Console.WriteLine("Endereço: " + pf.Endereco);
                Console.WriteLine("CPF: " + pf.Cpf);
                Console.WriteLine("RG: " + pf.Rg);
                Console.WriteLine("Valor de Compra: " + pf.Valor.ToString("C"));
                Console.WriteLine("Valor de Imposto: " + pf.ValorImposto.ToString("C"));
                Console.WriteLine("Ttoal a Pagar: " + pf.Total.ToString("C"));



            }
            else if (tipo == "j")
            {

                PessoaJuridica pj = new PessoaJuridica();

                pj.Nome = nome;
                pj.Endereco = endereco;

                Console.WriteLine("Informar CNPJ");
                pj.Cnpj = Console.ReadLine();
                Console.WriteLine("Informar Ie");
                pj.Ie = Console.ReadLine();

                Console.WriteLine("Informar Valor de Compra");
                pj.Valor = float.Parse(Console.ReadLine());

                pj.PagarImposto(pj.Valor);

                Console.WriteLine("Nome: " + pj.Nome);
                Console.WriteLine("Endereço: " + pj.Endereco);
                Console.WriteLine("CNPJ: " + pj.Cnpj);
                Console.WriteLine("IE: " + pj.Ie);
                Console.WriteLine("Valor de Compra: " + pj.Valor.ToString("C"));
                Console.WriteLine("Valor de Imposto: " + pj.ValorImposto.ToString("C"));
                Console.WriteLine("Ttoal a Pagar: " + pj.Total.ToString("C"));
            }
            else
            {
                Console.WriteLine("Valor informado de forma incorreta");
            }
        }
    }
}