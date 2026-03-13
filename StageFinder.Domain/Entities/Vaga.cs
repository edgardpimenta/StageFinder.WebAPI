using StageFinder.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace StageFinder.Domain.Entities
{
    public class Vaga
    {
        public Guid VagaId { get; set; }
        public string Localizacao { get; private set; } = string.Empty;
        public string NomeVaga { get; private set; } = string.Empty;
        public JobStatus Status { get; private set; } = JobStatus.Open;
        

        // Foreign key para Empresa
        public Guid EmpresaId { get; private set; }
        public Empresa Empresa { get; set; } = null!;


        // Método para fechar a vaga
        public void Fechar()
        {
            if (Status == JobStatus.Closed)
                throw new InvalidOperationException("A vaga já está fechada.");
            Status = JobStatus.Closed;
        }

        
        internal Vaga(string nomeVaga, string localizacao, Guid empresaId)
        {

            if (string.IsNullOrWhiteSpace(nomeVaga))
                throw new ArgumentNullException("nome da vaga não pode ser vazio");
            
            if (string.IsNullOrWhiteSpace(localizacao))
                throw new ArgumentNullException("Localização da vaga não pode ser vazia");

            NomeVaga = nomeVaga;
            Localizacao = localizacao;
            EmpresaId = empresaId;
            Status = JobStatus.Open;

        }
        public void FecharVaga()
        {
            if (Status == JobStatus.Closed)
                throw new InvalidOperationException("A vaga já está fechada.");
            Status = JobStatus.Closed;
        }
    }
}
