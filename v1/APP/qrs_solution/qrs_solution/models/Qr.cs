using System;
using System.Collections.Generic;
using System.Text;

namespace qrs_solution.models
{
    internal class Qr
    {
        private string id = "";
        private string codeSAP = "";
        private int serial;
        private string year = "";
        private string revision;
        private string supSAP = "";
        private DateTime createdAt;

        public string Id { get => id; set => id = value; }
        public string CodeSAP { get => codeSAP; set => codeSAP = value; }
        public int Serial { get => serial; set => serial = value; }
        public string Year { get => year; set => year = value; }
        public string Revision { get => revision; set => revision = value; }
        public string SupSAP { get => supSAP; set => supSAP = value; }
        public DateTime CreatedAt { get => createdAt; set => createdAt = value; }

        // Agregamos un constructor sin parámetros para permitir la deserialización JSON
        public Qr() { }

        public Qr(string id, string codeSAP, int serial, string year, string revision, string supSAP, DateTime createdAt)
        {
            this.Id = id;
            this.CodeSAP = codeSAP;
            this.Serial = serial;
            this.Year = year;
            this.Revision = revision;
            this.SupSAP = supSAP;
            this.CreatedAt = createdAt;
        }
        public Qr(string codeSAP, int serial, string year, string revision, string supSAP)
        {
            this.CodeSAP = codeSAP;
            this.Serial = serial;
            this.Year = year;
            this.Revision = revision;
            this.SupSAP = supSAP;
        }

        public override string ToString()
        {
            return $"{CodeSAP}*{Serial}/{Year}*{Revision}*{SupSAP}";
        }

    }
}
