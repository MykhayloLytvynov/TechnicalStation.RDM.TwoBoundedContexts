using Common.Application.Bus;
using Common.Application.Contract.Dal;
using Common.Application.Contract.Notification;
using TechnicalStation.Core.Application.Commands.Car.Modify;
using TechnicalStation.Core.Application.Commands.Car.Register;
using TechnicalStation.Core.Application.Commands.Car.Remove;
using TechnicalStation.Core.Application.Commands.CarInspection.Modify;
using TechnicalStation.Core.Application.Commands.CarInspection.ModifyIssueDescription;
using TechnicalStation.Core.Application.Commands.CarInspection.Register;
using TechnicalStation.Core.Application.Commands.CarInspection.Remove;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Modify;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Register;
using TechnicalStation.Core.Application.Commands.CarInspectionFinding.Remove;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.FinishInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Modify;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.ModifyRequiredExpertise;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Register;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.Remove;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.ScheduleInspectionTask;
using TechnicalStation.Core.Application.Commands.CarInspectionTask.StartInspectionTask;
using TechnicalStation.Core.Application.Commands.Customer.Modify;
using TechnicalStation.Core.Application.Commands.Customer.Register;
using TechnicalStation.Core.Application.Commands.Customer.Unregister;
using TechnicalStation.Core.Application.Commands.Order.Modify;
using TechnicalStation.Core.Application.Commands.Order.Register;
using TechnicalStation.Core.Application.Commands.Order.Remove;
using TechnicalStation.Core.Application.Commands.PartConsumption.Confirm;
using TechnicalStation.Core.Application.Commands.PartConsumption.MarkAsFailed;
using TechnicalStation.Core.Application.Commands.PartConsumption.Modify;
using TechnicalStation.Core.Application.Commands.PartConsumption.Register;
using TechnicalStation.Core.Application.Commands.PartConsumption.Remove;
using TechnicalStation.Core.Application.Commands.PartReservation.AssignToWork;
using TechnicalStation.Core.Application.Commands.PartReservation.Consume;
using TechnicalStation.Core.Application.Commands.PartReservation.Register;
using TechnicalStation.Core.Application.Commands.PartReservation.Release;
using TechnicalStation.Core.Application.Commands.PartReservation.Remove;
using TechnicalStation.Core.Application.Commands.Work.Modify;
using TechnicalStation.Core.Application.Commands.Work.Register;
using TechnicalStation.Core.Application.Commands.Work.Remove;
using TechnicalStation.Core.Application.Commands.Worker.Modify;
using TechnicalStation.Core.Application.Commands.Worker.Register;
using TechnicalStation.Core.Application.Commands.Worker.Unregister;
using TechnicalStation.Core.Application.Commands.WorkRecommendation.Register;
using TechnicalStation.Core.Application.Contract.Dal;
using TechnicalStation.Core.Application.Contract.Inventory;
using TechnicalStation.Core.Application.DomainEventHandlers;
using TechnicalStation.Core.DAL.Contract;

namespace TechnicalStation.Core.Application.Commands
{
    public class CommandBusConfigurator
    {
        public ICommandBus commandBus;
        //IDatabaseContextFactory databaseContextFactory;
        //IRepositoryFactory repositoryFactory;
        private EventHandlersSubscriptionConfigurator configurator;
        private INotificationService notificationService;
        private IInventoryServiceClient inventoryServiceClient;

        public CommandBusConfigurator(IInventoryServiceClient inventoryServiceClient,
            IRepositoryFactory repositoryFactory,
            INotificationService notificationService, 
            ICommandBus commandBus)
        {
            this.inventoryServiceClient = inventoryServiceClient;

            ConfigureHandlers(notificationService);

            ICustomerRepository customerRepository = repositoryFactory.Create<ICustomerRepository>();
            ICarRepository carRepository = repositoryFactory.Create<ICarRepository>();
            IOrderRepository orderRepository = repositoryFactory.Create<IOrderRepository>();

            IWorkerRepository workerRepository = repositoryFactory.Create<IWorkerRepository>();
            IWorkRepository workRepository = repositoryFactory.Create<IWorkRepository>();
            ICarInspectionRepository carInspectionRepository = repositoryFactory.Create<ICarInspectionRepository>();
            ICarInspectionTaskRepository carInspectionTaskRepository = repositoryFactory.Create<ICarInspectionTaskRepository>();
            ICarInspectionFindingRepository carInspectionFindingRepository = repositoryFactory.Create<ICarInspectionFindingRepository>();

            IWorkRecommendationRepository workRecommendationRepository = repositoryFactory.Create<IWorkRecommendationRepository>();
            IPartReservationRepository partReservationRepository = repositoryFactory.Create<IPartReservationRepository>();
            IPartConsumptionRepository partConsumptionRepository = repositoryFactory.Create<IPartConsumptionRepository>();

            //commandBus = new Common.Application.Bus.CommandBus();
            commandBus.Register(new RegisterCustomerCommandHandler(customerRepository));
            commandBus.Register(new UnregisterCustomerCommandHandler(customerRepository));
            commandBus.Register(new ModifyCustomerCommandHandler(customerRepository));

            commandBus.Register(new RegisterCarCommandHandler(customerRepository, carRepository));
            commandBus.Register(new ModifyCarCommandHandler(customerRepository, carRepository));
            commandBus.Register(new RemoveCarCommandHandler(customerRepository, carRepository, orderRepository));

            commandBus.Register(new RegisterOrderCommandHandler(orderRepository, customerRepository, carRepository));
            commandBus.Register(new ModifyOrderCommandHandler(orderRepository, customerRepository, carRepository));
            commandBus.Register(new RemoveOrderCommandHandler(orderRepository));

            commandBus.Register(new RegisterWorkerCommandHandler(workerRepository));
            commandBus.Register(new ModifyWorkerCommandHandler(workerRepository));
            commandBus.Register(new UnregisterWorkerCommandHandler(workerRepository, workRepository));

            commandBus.Register(new RegisterWorkCommandHandler(orderRepository, workerRepository, workRepository));
            commandBus.Register(new ModifyWorkCommandHandler(orderRepository, workerRepository, workRepository));
            commandBus.Register(new RemoveWorkCommandHandler(orderRepository, workRepository));

            commandBus.Register(new RegisterCarInspectionCommandHandler(carInspectionRepository, orderRepository));
            commandBus.Register(new RemoveCarInspectionCommandHandler(carInspectionRepository));
            commandBus.Register(new ModifyCarInspectionCommandHandler(carInspectionRepository, orderRepository));
            commandBus.Register(new ModifyCarInspectionIssueDescriptionCommandHandler(carInspectionRepository, orderRepository));

            commandBus.Register(new RegisterCarInspectionTaskCommandHandler(carInspectionTaskRepository, carInspectionRepository, workerRepository));
            commandBus.Register(new ModifyCarInspectionTaskCommandHandler(carInspectionTaskRepository, carInspectionRepository, workerRepository));
            commandBus.Register(new ModifyCarInspectionTaskRequiredExpertiseCommandHandler(carInspectionTaskRepository, carInspectionRepository, workerRepository));
            commandBus.Register(new RemoveCarInspectionTaskCommandHandler(carInspectionTaskRepository));
            commandBus.Register(new ScheduleInspectionTaskCommandHandler(carInspectionTaskRepository, carInspectionRepository, workerRepository));
            commandBus.Register(new StartInspectionTaskCommandHandler(carInspectionTaskRepository, carInspectionRepository, workerRepository));
            commandBus.Register(new FinishInspectionTaskCommandHandler(carInspectionTaskRepository, carInspectionRepository, workerRepository));

            commandBus.Register(new RegisterCarInspectionFindingCommandHandler(carInspectionTaskRepository, carInspectionFindingRepository));
            commandBus.Register(new RemoveCarInspectionFindingCommandHandler(carInspectionTaskRepository, carInspectionFindingRepository));
            commandBus.Register(new ModifyCarInspectionFindingCommandHandler(carInspectionTaskRepository, carInspectionFindingRepository));

            commandBus.Register(new RegisterWorkRecommendationCommandHandler(workRecommendationRepository, carInspectionFindingRepository, workRepository));

            commandBus.Register(new RegisterPartReservationCommandHandler(partReservationRepository, workRepository, workerRepository, inventoryServiceClient));
            commandBus.Register(new RemovePartReservationCommandHandler(partReservationRepository));
            commandBus.Register(new AssignToWorkPartReservationCommandHandler(partReservationRepository, workRepository, workerRepository));
            commandBus.Register(new ConsumePartReservationCommandHandler(partReservationRepository, workRepository, workerRepository));
            commandBus.Register(new ReleasePartReservationCommandHandler(partReservationRepository, workRepository, workerRepository));

            commandBus.Register(new RegisterPartConsumptionCommandHandler(partConsumptionRepository, workRepository, partReservationRepository, workerRepository, inventoryServiceClient));
            commandBus.Register(new RemovePartConsumptionCommandHandler(partConsumptionRepository));
            commandBus.Register(new ModifyPartConsumptionCommandHandler(partConsumptionRepository, workRepository, partReservationRepository, workerRepository));
            commandBus.Register(new ConfirmPartConsumptionCommandHandler(partConsumptionRepository, workRepository, partReservationRepository, workerRepository));
            commandBus.Register(new MarkAsFailedPartConsumptionCommandHandler(partConsumptionRepository, workRepository, partReservationRepository, workerRepository));
        }

        private void ConfigureHandlers(INotificationService notificationService)
        {
            if (configurator == null)
            {
                configurator = new EventHandlersSubscriptionConfigurator();
                configurator.Configure(notificationService);
            }
        }
    }
}
