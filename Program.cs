using System;
using System.Collections.Generic;
using System.Linq;

namespace AutomacaoClinica
{
    // 1. Definição do Objeto Agendamento
    public class Agendamento
    {
        public string PacienteNome { get; set; }
        public DateTime DataHora { get; set; }
        public string Especialidade { get; set; }

        public override string ToString()
        {
            return $"[CONSULTA] {DataHora:dd/MM/yyyy HH:mm} - Paciente: {PacienteNome} ({Especialidade})";
        }
    }

    class Program
    {
        // Lista que simula o nosso banco de dados na memória
        static List<Agendamento> agendaDB = new List<Agendamento>();

        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE GESTÃO CLÍNICA v1.0 ===");

            while (true)
            {
                Console.WriteLine("\n1. Novo Agendamento\n2. Ver Agenda\n3. Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                if (opcao == "1") MarcarConsulta();
                else if (opcao == "2") ExibirAgenda();
                else break;
            }
        }

        static void MarcarConsulta()
        {
            Console.Write("\nNome do Paciente: ");
            string nome = Console.ReadLine();

            Console.Write("Especialidade (Ex: Dermatologia): ");
            string esp = Console.ReadLine();

            Console.Write("Data e Hora (Ex: 10/05/2026 14:30): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime dataDigitada))
            {
                // 2. Lógica de Automação: Verificação de Conflito
                bool horarioOcupado = agendaDB.Any(a => a.DataHora == dataDigitada);

                if (horarioOcupado)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("⚠️ ERRO: Já existe um agendamento para este horário exato!");
                    Console.ResetColor();
                }
                else
                {
                    // Adiciona à "base de dados"
                    agendaDB.Add(new Agendamento
                    {
                        PacienteNome = nome,
                        DataHora = dataDigitada,
                        Especialidade = esp
                    });

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✅ Agendamento realizado com sucesso!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("❌ Formato de data inválido.");
            }
        }

        static void ExibirAgenda()
        {
            Console.WriteLine("\n--- AGENDA COMPLETA ---");
            var listaOrdenada = agendaDB.OrderBy(a => a.DataHora).ToList();

            if (listaOrdenada.Count == 0) Console.WriteLine("Nenhum agendamento encontrado.");

            foreach (var consulta in listaOrdenada)
            {
                Console.WriteLine(consulta);
            }
        }
    }
}