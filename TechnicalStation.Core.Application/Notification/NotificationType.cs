namespace TechnicalStation.Core.Application.Notification
{
    public enum NotificationType
    {
        CarAdded,
        CarRemoved,
        CarUpdated,

        CustomerAdded,
        CustomerRemoved,
        CustomerUpdated,

        OrderAdded,
        OrderRemoved,
        OrderUpdated,

        WorkAdded,
        WorkRemoved,
        WorkUpdated,

        WorkerAdded,
        WorkerRemoved,
        WorkerUpdated,
        PasswordChanged,

        CreateCarInspection,
        DeleteCarInspection,
        UpdateCarInspection,
        UpdateCarInspectionIssueDescription,

        CreateCarInspectionFinding,
        DeleteCarInspectionFinding,
        UpdateCarInspectionFinding,

        CreateCarInspectionTask,
        FinishInspectionTask,
        StartInspectionTask,
        UpdateCarInspectionTaskRequiredExpertise,
        UpdateCarInspectionTask,
        UpdateCarInspectionTaskWorkerId,
        DeleteCarInspectionTask,
        ScheduleInspectionTask,

        CreateWorkRecommendation,
        DeleteWorkRecommendation,
        ApproveWorkRecommendation,
        CompleteWorkOnWorkRecommendation,
        ConvertWorkRecommendationToWork,
        RejectWorkRecommendation,
        UpdateWorkRecommendationCustomerApprovalNotes,
        UpdateWorkRecommendation,

        AssignToWorkPartReservation,
        ConsumePartReservation,
        CreatePartReservation,
        DeletePartReservation,
        MarkAsExpiredPartReservation,
        ReleasePartReservation,
        UpdatePartReservation,

        ConfirmPartConsumption,
        MarkAsFailedPartConsumption,
        UpdatePartConsumption,
        DeletePartConsumption,
        CreatePartConsumption,
        ReversePartConsumption
    }
}
