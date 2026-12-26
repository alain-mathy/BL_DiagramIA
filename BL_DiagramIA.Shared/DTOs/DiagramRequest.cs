using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DiagramIA.Shared.DTOs
{
    public class DiagramRequest
    {
        public string Prompt { get; set; } = string.Empty;
        public string DiagramType { get; set; } = "flowchart"; // flowchart, sequence, erDiagram, classDiagram
    }
}
