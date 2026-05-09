using Common.Domain.Rules;

namespace TechnicalStation.Core.Domain.CarInspectionTask.Rules
{

	public class RequiredExpertiseCannotBeEmptyRule : IRule
	{
		string requiredExpertise;
		
		
		public RequiredExpertiseCannotBeEmptyRule(string requiredExpertise)
		{
			this.requiredExpertise = requiredExpertise;
			
		}
		
		public bool IsBroken() => string.IsNullOrEmpty(requiredExpertise);
		
		public string Message => "RequiredExpertise cannot be empty.";
	}
}

