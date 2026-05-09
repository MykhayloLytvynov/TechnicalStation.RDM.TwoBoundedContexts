using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.WorkRecommendation.Rules
{

	public class DescriptionCannotBeEmptyRule : IRule
	{
		string description;
		
		
		public DescriptionCannotBeEmptyRule(string description)
		{
			this.description = description;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(description);
		
		public string Message => "Description cannot be empty.";
	}
}

