using System;
using System.Collections.Generic;
using System.Text;
using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.Order.Rules
{
    public class StartDateCannotExceedFinishDateRule : IRule
    {
        private readonly DateTime _startDate;
        private readonly DateTime _finishDate;

        public StartDateCannotExceedFinishDateRule(DateTime startDate, DateTime finishDate)
        {
            _startDate = startDate;
            _finishDate = finishDate;
        }

        public bool IsBroken() => _startDate > _finishDate;

        public string Message => "The start date cannot be greater than the end date";
    }
}
