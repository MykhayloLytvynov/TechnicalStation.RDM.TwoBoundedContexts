using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.CarInspection.Rules
{

	public class IssueDescriptionCannotBeEmptyRule : IRule
	{
		string issueDescription;
		
		
		public IssueDescriptionCannotBeEmptyRule(string issueDescription)
		{
			this.issueDescription = issueDescription;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(issueDescription);
		
		public string Message => "IssueDescription cannot be empty.";
	}
}

