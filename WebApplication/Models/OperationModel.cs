using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public enum OperationType
    {
        ADD,
        SUBTRACT,
        MULTIPLY
    }

    public class OperationRequest
    {
        [Required]
        public OperationType OperationType { get; set; }

        [Required]
        public decimal FirstOperand { get; set; }

        [Required]
        public decimal SecondOperand { get; set; }
    }

    public class OperationResponse
    {
        public bool Success { get; set; }
        public OperationData? Data { get; set; }
        public string? Error { get; set; }
    }

    public class OperationData
    {
        public decimal Result { get; set; }
    }
}