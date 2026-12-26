using BL_DiagramIA.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DiagramIA.Shared.Interfaces
{
    public interface IDiagramService
    {
        Task<DiagramResponse> GenerateDiagramAsync(DiagramRequest request);
    }
}
