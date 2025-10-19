using WebApplication.Models;

namespace WebApplication.Services
{
    public interface IOperationService
    {
        decimal PerformOperation(OperationType operationType, decimal firstOperand, decimal secondOperand);
    }

    public class OperationService : IOperationService
    {
        public decimal PerformOperation(OperationType operationType, decimal firstOperand, decimal secondOperand)
        {
            return operationType switch
            {
                OperationType.ADD => firstOperand + secondOperand,
                OperationType.SUBTRACT => firstOperand - secondOperand,
                OperationType.MULTIPLY => firstOperand * secondOperand,
                _ => throw new ArgumentException($"Unsupported operation type: {operationType}")
            };
        }
    }
}