using System;

namespace AromaGrao
{
	class Pedido
	{
		public double CalcularTotal(double valor, int quantidade)
		{
			return valor * quantidade;
		}

		public double AplicarDesconto(double total)
		{
			if (total >= 100)
			{
				return total * 0.90;
			}

			return total;
		}

		public string StatusPedido(double total)
		{
			if (total < 20)
			{
				return "Pequeno";
			}

			if (total < 100)
			{
				return "Médio";
			}

			return "Grande";
		}
	}

	class Program
	{
		static void Main(string[] args)
		{
			Pedido pedido = new Pedido();

			Console.WriteLine("");
			Console.WriteLine("     CAFETERIA AROMA & GRÃO");
			Console.WriteLine("");

			Console.Write("Informe o valor do produto: R$ ");
			double valor = Convert.ToDouble(Console.ReadLine());

			Console.Write("Informe a quantidade: ");
			int quantidade = Convert.ToInt32(Console.ReadLine());

			double subtotal = pedido.CalcularTotal(valor, quantidade);
			double total = pedido.AplicarDesconto(subtotal);
			string classificacao = pedido.StatusPedido(total);

			Console.WriteLine();
			Console.WriteLine(" RESUMO DO PEDIDO ");
			Console.WriteLine($"Subtotal: R$ {subtotal:F2}");

			if (subtotal != total)
			{
				Console.WriteLine($"Desconto: R$ {(subtotal - total):F2}");
			}
			else
			{
				Console.WriteLine("Desconto: R$ 0,00");
			}

			Console.WriteLine($"Valor Final: R$ {total:F2}");
			Console.WriteLine($"Classificação: {classificacao}");

			Console.WriteLine();
			Console.WriteLine("Pedido registrado com sucesso!");
			Console.WriteLine("");
			Console.WriteLine("Pressione qualquer tecla para finalizar...");
			Console.ReadKey();
		}
	}
}