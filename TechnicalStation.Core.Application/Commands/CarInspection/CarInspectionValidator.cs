using System.Threading.Tasks;
using TechnicalStation.Core.Application.Activity;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Domain.CarInspection;

namespace TechnicalStation.Core.Application.Commands.CarInspection
{
	public class CarInspectionValidator : ICarInspectionValidator
	{
		private CheckIfCarInspectionExistsActivity checkIfCarInspectionExistsActivity;
		private CheckIfOrderExistsActivity checkIfOrderExistsActivity;
		
		
		public CarInspectionValidator(ICarInspectionRepository carInspectionRepository , IOrderRepository orderRepository)
		{
			this.checkIfCarInspectionExistsActivity = new CheckIfCarInspectionExistsActivity(carInspectionRepository);
			this.checkIfOrderExistsActivity = new CheckIfOrderExistsActivity(orderRepository);
			
		}
		
		public async Task Validate(Domain.CarInspection.CarInspection carInspection)
		{
			await this.checkIfOrderExistsActivity.Execute(carInspection.OrderId);
			
			await this.checkIfCarInspectionExistsActivity.Execute(carInspection, true);
		}
	}
}

