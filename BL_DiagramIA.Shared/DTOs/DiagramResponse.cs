using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DiagramIA.Shared.DTOs
{
    public class DiagramResponse
    {
        public string MermaidCode { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
