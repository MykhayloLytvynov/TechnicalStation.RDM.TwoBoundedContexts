use orders;

DROP TABLE IF EXISTS `WorkRecommendation`;

CREATE TABLE IF NOT EXISTS `WorkRecommendation`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`CarInspectionFindingId` int  NOT NULL,
	`Description` text  NOT NULL,
	`WorkRecommendationStatus` tinyint  NOT NULL,
	`WorkRecommendationPriority` tinyint  NOT NULL,
	`EstimatedCost` decimal(18,5)  NOT NULL,
	`EstimatedHours` decimal(18,5)  NOT NULL,
	`EstimatedStartDateTime` datetime(3)  NOT NULL,
	`IsSafetyCritical` bit  NOT NULL,
	`ApprovedCost` decimal(18,5)  NULL,
	`CustomerApprovalNotes` text  NULL,
	`CustomerRejectNotes` text  NULL,
	`WorkId` int  NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddWorkRecommendation	;
delimiter $$

CREATE PROCEDURE  AddWorkRecommendation(
	IN CarInspectionFindingId int,
	IN Description text,
	IN WorkRecommendationStatus tinyint,
	IN WorkRecommendationPriority tinyint,
	IN EstimatedCost decimal(18,5),
	IN EstimatedHours decimal(18,5),
	IN EstimatedStartDateTime datetime(3),
	IN IsSafetyCritical bit,
	IN ApprovedCost decimal(18,5),
	IN CustomerApprovalNotes text,
	IN CustomerRejectNotes text,
	IN WorkId int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `WorkRecommendation` (
	`CarInspectionFindingId`,
	`Description`,
	`WorkRecommendationStatus`,
	`WorkRecommendationPriority`,
	`EstimatedCost`,
	`EstimatedHours`,
	`EstimatedStartDateTime`,
	`IsSafetyCritical`,
	`ApprovedCost`,
	`CustomerApprovalNotes`,
	`CustomerRejectNotes`,
	`WorkId`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	CarInspectionFindingId,
	Description,
	WorkRecommendationStatus,
	WorkRecommendationPriority,
	EstimatedCost,
	EstimatedHours,
	EstimatedStartDateTime,
	IsSafetyCritical,
	ApprovedCost,
	CustomerApprovalNotes,
	CustomerRejectNotes,
	WorkId,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateWorkRecommendation	;
delimiter $$

CREATE PROCEDURE  UpdateWorkRecommendation
	(IN Id int,
	IN CarInspectionFindingId int,
	IN Description text,
	IN WorkRecommendationStatus tinyint,
	IN WorkRecommendationPriority tinyint,
	IN EstimatedCost decimal(18,5),
	IN EstimatedHours decimal(18,5),
	IN EstimatedStartDateTime datetime(3),
	IN IsSafetyCritical bit,
	IN ApprovedCost decimal(18,5),
	IN CustomerApprovalNotes text,
	IN CustomerRejectNotes text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `WorkRecommendation`
	SET
	`CarInspectionFindingId` = CarInspectionFindingId,
	`Description` = Description,
	`WorkRecommendationStatus` = WorkRecommendationStatus,
	`WorkRecommendationPriority` = WorkRecommendationPriority,
	`EstimatedCost` = EstimatedCost,
	`EstimatedHours` = EstimatedHours,
	`EstimatedStartDateTime` = EstimatedStartDateTime,
	`IsSafetyCritical` = IsSafetyCritical,
	`ApprovedCost` = ApprovedCost,
	`CustomerApprovalNotes` = CustomerApprovalNotes,
	`CustomerRejectNotes` = CustomerRejectNotes,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `WorkRecommendation`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateWorkRecommendationWorkId	;
delimiter $$


CREATE PROCEDURE  `UpdateWorkRecommendationWorkId`
(IN Id int,
IN WorkId int,
IN ModifyTime datetime(3))

BEGIN

UPDATE `WorkRecommendation`
SET
`WorkId` = WorkId,
`ModifyTime` = ModifyTime
WHERE id = Id;

end$$
delimiter ;

drop procedure if exists DeleteWorkRecommendation;
delimiter $$
create procedure DeleteWorkRecommendation(IN Id INT)
begin

delete from `WorkRecommendation` where `WorkRecommendation`.id = Id;

end$$
delimiter ;

drop procedure if exists GetWorkRecommendationById	;
delimiter $$


CREATE PROCEDURE GetWorkRecommendationById(IN Id int)

BEGIN

SELECT * FROM `WorkRecommendation` WHERE `WorkRecommendation`.id = Id;

end$$
delimiter ;

drop procedure if exists GetWorkRecommendationCollection;
delimiter $$


CREATE PROCEDURE GetWorkRecommendationCollection()

BEGIN

SELECT * FROM `WorkRecommendation`;

end$$
delimiter ;
