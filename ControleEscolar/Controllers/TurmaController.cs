using Bogus;
using Bogus.Extensions.Brazil;
using ControleEscolar.Entities;
using ControleEscolar.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEscolar.Controllers
{
    /// <summary>
    /// Controlador para fluxos de cadastro, consulta etc de turmas
    /// </summary>
    public class TurmaController
    {
        /// <summary>
        /// Método para gerar os dados de uma turma, com professor e alunos
        /// </summary>
        public void GerarTurma()
        {
            //Gerador de professor
            var professorFaker = new Faker<Professor>("pt_BR")
                .RuleFor(p => p.Nome, f => f.Name.FullName())
                .RuleFor(p => p.Cpf, f => f.Person.Cpf())
                .RuleFor(p => p.Disciplina, f => f.PickRandom(new[] {
                    "Português", "Matemática", "História", "Geografia", "Física", "Química", "Biologia"
                }));

            //Gerador de aluno
            var alunoFaker = new Faker<Aluno>("pt_BR")
                .RuleFor(a => a.Nome, f => f.Name.FullName())
                .RuleFor(a => a.Cpf, f => f.Person.Cpf())
                .RuleFor(a => a.Matricula, f => "A" + f.Random.Number(1000, 9999));

            //Gerador as turmas
            var turmaFaker = new Faker<Turma>("pt_BR")
                .RuleFor(t => t.Nome, f => "T" + f.Random.Number(1000, 9999))
                .RuleFor(t => t.DataInicio, f => f.Date.Future())
                .RuleFor(t => t.Professor, f => professorFaker.Generate())
                .RuleFor(t => t.Alunos, f => alunoFaker.Generate(f.Random.Number(3, 10)));

            //Criar uma turma
            var turma = turmaFaker.Generate();

            //Imprimindo os dados
            Console.WriteLine("\n**** TURMA ****\n");
            Console.WriteLine($"ID.............: {turma.Id}");
            Console.WriteLine($"NOME...........: {turma.Nome}");
            Console.WriteLine($"DATA DE INICIO.: {turma.DataInicio}");
            Console.WriteLine($"PROFESSOR......: {turma.Professor.Nome}");
            Console.WriteLine($"CPF............: {turma.Professor.Cpf}");
            Console.WriteLine($"DISCIPLINA.....: {turma.Professor.Disciplina}");
            foreach (var aluno in turma.Alunos)
            {
                Console.WriteLine($"\tALUNO......: {aluno.Nome}");
                Console.WriteLine($"\tCPF........: {aluno.Cpf}");
                Console.WriteLine($"\tMATRICULA..: {aluno.Matricula}");
                Console.WriteLine("\t...");
            }

            //Criando um objeto da camada de serviço de XML
            var turmaServiceXml = new TurmaServiceXml();
            turmaServiceXml.Exportar(turma); //exportando os dados da turma
            Console.WriteLine("\nARQUIVO XML GERADO COM SUCESSO!");

            //Criando um objeto da camada de serviço de JSON
            var turmaServiceJson = new TurmaServiceJson();
            turmaServiceJson.Exportar(turma); //exportando os dados da turma
            Console.WriteLine("\nARQUIVO JSON GERADO COM SUCESSO!");
        }
    }
}



