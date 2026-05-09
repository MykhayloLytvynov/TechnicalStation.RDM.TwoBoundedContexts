use orders;

DROP TABLE IF EXISTS `CarInspection`;

CREATE TABLE IF NOT EXISTS `CarInspection`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`OrderId` int  NOT NULL,
	`IssueDescription` text  NOT NULL,
	`CustomerConcerns` text  NOT NULL,
	`CarInspectionType` tinyint  NOT NULL,
	`CarInspectionStatus` tinyint  NOT NULL,
	`ScheduledDate` datetime(3)  NULL,
	`ActualStartDate` datetime(3)  NULL,
	`ActualCompleteDate` datetime(3)  NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;


drop procedure if exists AddCarInspection	;
delimiter $$

CREATE PROCEDURE  AddCarInspection(
	IN OrderId int,
	IN IssueDescription text,
	IN CustomerConcerns text,
	IN CarInspectionType tinyint,
	IN CarInspectionStatus tinyint,
	IN ScheduledDate datetime(3),
	IN ActualStartDate datetime(3),
	IN ActualCompleteDate datetime(3),
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `CarInspection` (
	`OrderId`,
	`IssueDescription`,
	`CustomerConcerns`,
	`CarInspectionType`,
	`CarInspectionStatus`,
	`ScheduledDate`,
	`ActualStartDate`,
	`ActualCompleteDate`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	OrderId,
	IssueDescription,
	CustomerConcerns,
	CarInspectionType,
	CarInspectionStatus,
	ScheduledDate,
	ActualStartDate,
	ActualCompleteDate,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;



drop procedure if exists UpdateCarInspection	;
delimiter $$

CREATE PROCEDURE  UpdateCarInspection
	(IN Id int,
	IN OrderId int,
	IN CustomerConcerns text,
	IN CarInspectionType tinyint,
	IN CarInspectionStatus tinyint,
	IN ActualStartDate datetime(3),
	IN ActualCompleteDate datetime(3),
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `CarInspection`
	SET
	`OrderId` = OrderId,
	`CustomerConcerns` = CustomerConcerns,
	`CarInspectionType` = CarInspectionType,
	`CarInspectionStatus` = CarInspectionStatus,
	`ActualStartDate` = ActualStartDate,
	`ActualCompleteDate` = ActualCompleteDate,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `CarInspection`.`Id` = Id;
	
end$$
delimiter ;


drop procedure if exists GetCarInspectionById	;
delimiter $$


CREATE PROCEDURE GetCarInspectionById(IN Id int)

BEGIN

SELECT * FROM `CarInspection` WHERE `CarInspection`.id = Id;

end$$
delimiter ;


drop procedure if exists GetCarInspectionCollection;
delimiter $$


CREATE PROCEDURE GetCarInspectionCollection()

BEGIN

SELECT * FROM `CarInspection`;

end$$
delimiter ;


drop procedure if exists GetCarInspectionCollectionByOrderId;
delimiter $$


CREATE PROCEDURE GetCarInspectionCollectionByOrderId(IN OrderId int)

BEGIN

SELECT * FROM `CarInspection` WHERE `CarInspection`.`OrderId` = OrderId;

end$$
delimiter ;


drop procedure if exists UpdateCarInspectionIssueDescription	;
delimiter $$


CREATE PROCEDURE  `UpdateCarInspectionIssueDescription`
(IN Id int,
IN IssueDescription text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `CarInspection`
SET
`IssueDescription` = IssueDescription,
`ModifyTime` = ModifyTime
WHERE id = Id;

end$$
delimiter ;


drop procedure if exists UpdateCarInspectionScheduledDate	;
delimiter $$


CREATE PROCEDURE  `UpdateCarInspectionScheduledDate`
(IN Id int,
IN ScheduledDate datetime(3),
IN ModifyTime datetime(3))

BEGIN

UPDATE `CarInspection`
SET
`ScheduledDate` = ScheduledDate,
`ModifyTime` = ModifyTime
WHERE id = Id;

end$$
delimiter ;

drop procedure if exists DeleteCarInspection;
delimiter $$
create procedure DeleteCarInspection(IN Id INT)
begin

delete from `CarInspection` where `CarInspection`.id = Id;

end$$
delimiter ;


