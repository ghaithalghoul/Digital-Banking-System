using Digital_Banking_System.Dto;
using FluentValidation;

namespace Digital_Banking_System.Validators
{
    public class DepositValidator : AbstractValidator<DepositDto>
    {
        public DepositValidator() 
        {
            RuleFor(x => x.AccountId).GreaterThan(0);
            RuleFor(x => x.Amount).GreaterThan(0).LessThanOrEqualTo(100000); ;


        }
    }
}
