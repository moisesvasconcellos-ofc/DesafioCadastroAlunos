namespace Aula21_Desafio
{
    public class Program
    {
        public static void Main()
        {
            List<string> alunos = new List<string>();

            int opcao;

            do
            {
                Console.Clear();

                Console.WriteLine("===== SISTEMA DE ALUNOS =====");
                Console.WriteLine("1 - Cadastrar aluno");
                Console.WriteLine("2 - Listar alunos");
                Console.WriteLine("3 - Remover aluno");
                Console.WriteLine("4 - Pesquisar aluno");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("==============================");

                Console.Write("Escolha uma opção: ");
                string entrada = Console.ReadLine()!;

                bool opcaoValida = int.TryParse(entrada, out opcao);

                if (!opcaoValida)
                {
                    Console.WriteLine("\nDigite somente números.");
                    Pausar();
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        CadastrarAluno(alunos);
                        break;

                    case 2:
                        ListarAlunos(alunos);
                        break;

                    case 3:
                        RemoverAluno(alunos);
                        break;

                    case 4:
                        PesquisarAluno(alunos);
                        break;

                    case 0:
                        Console.WriteLine("\nPrograma encerrado.");
                        break;

                    default:
                        Console.WriteLine("\nOpção inválida.");
                        Pausar();
                        break;
                }

            } while (opcao != 0);
        }

        public static void CadastrarAluno(List<string> alunos)
        {
            Console.Clear();

            Console.WriteLine("===== CADASTRAR ALUNO =====");

            Console.Write("Digite o nome do aluno: ");
            string nome = Console.ReadLine()!.Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("\nO nome não pode ficar vazio.");
            }
            else if (alunos.Contains(nome, StringComparer.OrdinalIgnoreCase))
            {
                Console.WriteLine("\nEsse aluno já está cadastrado.");
            }
            else
            {
                alunos.Add(nome);

                Console.WriteLine("\nAluno cadastrado com sucesso.");
            }

            Pausar();
        }

        public static void ListarAlunos(List<string> alunos)
        {
            Console.Clear();

            Console.WriteLine("===== ALUNOS CADASTRADOS =====");

            if (alunos.Count == 0)
            {
                Console.WriteLine("Nenhum aluno cadastrado.");
            }
            else
            {
                for (int i = 0; i < alunos.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {alunos[i]}");
                }

                Console.WriteLine($"\nTotal de alunos: {alunos.Count}");
            }

            Pausar();
        }

        public static void RemoverAluno(List<string> alunos)
        {
            Console.Clear();

            Console.WriteLine("===== REMOVER ALUNO =====");

            if (alunos.Count == 0)
            {
                Console.WriteLine("Não existem alunos para remover.");
                Pausar();
                return;
            }

            for (int i = 0; i < alunos.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {alunos[i]}");
            }

            Console.Write("\nDigite o número do aluno: ");
            string entrada = Console.ReadLine()!;

            bool numeroValido = int.TryParse(entrada, out int numeroAluno);

            if (!numeroValido)
            {
                Console.WriteLine("\nDigite um número válido.");
            }
            else if (numeroAluno < 1 || numeroAluno > alunos.Count)
            {
                Console.WriteLine("\nAluno não encontrado.");
            }
            else
            {
                int indice = numeroAluno - 1;
                string alunoRemovido = alunos[indice];

                alunos.RemoveAt(indice);

                Console.WriteLine($"\n{alunoRemovido} foi removido com sucesso.");
            }

            Pausar();
        }

        public static void PesquisarAluno(List<string> alunos)
        {
            Console.Clear();

            Console.WriteLine("===== PESQUISAR ALUNO =====");

            Console.Write("Digite o nome do aluno: ");
            string nomePesquisado = Console.ReadLine()!.Trim();

            bool encontrado = false;

            foreach (string aluno in alunos)
            {
                if (aluno.Equals(
                    nomePesquisado,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nAluno encontrado: {aluno}");
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\nAluno não encontrado.");
            }

            Pausar();
        }

        public static void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}