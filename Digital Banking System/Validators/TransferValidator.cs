using Digital_Banking_System.Dto;
using FluentValidation;

namespace Digital_Banking_System.Validators
{
    public class TransferValidator : AbstractValidator<TransferDto>
    {
        public TransferValidator() 
        {
            RuleFor(x => x.SenderAccountId).GreaterThan(0);
            RuleFor(x => x.ReceiverAccountId).GreaterThan(0);
            RuleFor(x => x).Must(x => x.SenderAccountId !=x.ReceiverAccountId)
                .WithMessage("Sender and receiver cannot be the same");
        }
    }
}
