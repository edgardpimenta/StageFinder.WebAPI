using StageFinder.Domain.Enums;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace StageFinder.Domain.Entities
{
    public class Empresa
    {
        public Guid EmpresaId { get; set; }
        public string NomeEmpresa { get; private set; } = string.Empty;

        private readonly List<Vaga> Vagas = new();
        public IReadOnlyCollection<Vaga> vagas => Vagas.AsReadOnly();


        //Método para publicar a vaga 

        public void PublicarVaga(string nomeVaga, string localizacao)
        {
            if (string.IsNullOrWhiteSpace(nomeVaga))
                throw new ArgumentException(nameof(nomeVaga), "Título da vaga não pode ser vazio");

            if (Vagas.Any(v => v.NomeVaga == nomeVaga && v.Status == JobStatus.Open))
            {
                throw new InvalidOperationException("Já existe uma vaga aberta com esse nome.");
            }

            var novaVaga = new Vaga(nomeVaga, localizacao, this.EmpresaId);

            Vagas.Add(novaVaga);
        }



        //construtor para garantir que o nome da empresa seja fornecido
        public Empresa(string nomeEmpresa)
        {
            if (string.IsNullOrWhiteSpace(nomeEmpresa))
            {
                throw new ArgumentNullException("Nome da empresa não pode ser vazio",
                    NomeEmpresa = nomeEmpresa
                 );
            }
        }
           public void FecharVaga(Guid vagaId)
        {
            Vagas.Any(v => v.VagaId == vagaId && v.Status == JobStatus.Closed);

            if (vagas == null)
            {
                throw new InvalidOperationException("Vaga não encontrada ou já fechada.");
                
            }
        }
    

    }
}

