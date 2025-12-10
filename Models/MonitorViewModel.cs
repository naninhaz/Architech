


using System;

namespace architech.Models
{
    public class MonitorViewModel
    {
        public string? NomeSala { get; set; }
        public double Temperatura { get; set; }
        public string? Status { get; set; }
        public string? CorStatus { get; set; }
        public DateTime UltimaLeitura { get; set; }
    }
}