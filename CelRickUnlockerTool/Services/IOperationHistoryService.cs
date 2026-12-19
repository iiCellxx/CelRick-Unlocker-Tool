using System;
using System.Collections.Generic;
using CelRickUnlockerTool.Models;

namespace CelRickUnlockerTool.Services
{
    public interface IOperationHistoryService
    {
        IReadOnlyList<OperationLog> GetAll();
        IReadOnlyList<OperationLog> Search(string? query, string? operationFilter = null);
        void Add(OperationLog log);
        void Clear();
        string ExportReport();
    }
}
