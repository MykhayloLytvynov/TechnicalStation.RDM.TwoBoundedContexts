use orders;

DROP TABLE IF EXISTS `CarInspectionTask`;

CREATE TABLE IF NOT EXISTS `CarInspectionTask`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`CarInspectionId` int  NOT NULL,
	`WorkerId` int  NOT NULL,
	`CarSystem` text  NOT NULL,
	`CarSubSystem` text  NOT NULL,
	`CarInspectionTaskStatus` tinyint  NOT NULL,
	`ScheduledDateTime` datetime(3)  NULL,
	`ActualStartDateTime` datetime(3)  NULL,
	`ActualFinishDateTime` datetime(3)  NULL,
	`RequiredExpertise` text  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddCarInspectionTask	;
delimiter $$

CREATE PROCEDURE  AddCarInspectionTask(
	IN CarInspectionId int,
	IN WorkerId int,
	IN CarSystem text,
	IN CarSubSystem text,
	IN CarInspectionTaskStatus tinyint,
	IN ScheduledDateTime datetime(3),
	IN ActualStartDateTime datetime(3),
	IN ActualFinishDateTime datetime(3),
	IN RequiredExpertise text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `CarInspectionTask` (
	`CarInspectionId`,
	`WorkerId`,
	`CarSystem`,
	`CarSubSystem`,
	`CarInspectionTaskStatus`,
	`ScheduledDateTime`,
	`ActualStartDateTime`,
	`ActualFinishDateTime`,
	`RequiredExpertise`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	CarInspectionId,
	WorkerId,
	CarSystem,
	CarSubSystem,
	CarInspectionTaskStatus,
	ScheduledDateTime,
	ActualStartDateTime,
	ActualFinishDateTime,
	RequiredExpertise,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateCarInspectionTask	;
delimiter $$

CREATE PROCEDURE  UpdateCarInspectionTask
	(IN Id int,
	IN CarInspectionId int,
	IN CarSystem text,
	IN CarSubSystem text,
	IN CarInspectionTaskStatus tinyint,
	IN ScheduledDateTime datetime(3),
	IN ActualStartDateTime datetime(3),
	IN ActualFinishDateTime datetime(3),
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `CarInspectionTask`
	SET
	`CarInspectionId` = CarInspectionId,
	`CarSystem` = CarSystem,
	`CarSubSystem` = CarSubSystem,
	`CarInspectionTaskStatus` = CarInspectionTaskStatus,
	`ScheduledDateTime` = ScheduledDateTime,
	`ActualStartDateTime` = ActualStartDateTime,
	`ActualFinishDateTime` = ActualFinishDateTime,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `CarInspectionTask`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateCarInspectionTaskRequiredExpertise	;
delimiter $$


CREATE PROCEDURE  `UpdateCarInspectionTaskRequiredExpertise`
(IN Id int,
IN RequiredExpertise text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `CarInspectionTask`
SET
`RequiredExpertise` = RequiredExpertise,
`ModifyTime` = ModifyTime
WHERE `CarInspectionTask`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdateCarInspectionTaskWorkerId	;
delimiter $$


CREATE PROCEDURE  `UpdateCarInspectionTaskWorkerId`
(IN Id int,
IN WorkerId int,
IN ModifyTime datetime(3))

BEGIN

UPDATE `CarInspectionTask`
SET
`WorkerId` = WorkerId,
`ModifyTime` = ModifyTime
WHERE `CarInspectionTask`.id = Id;

end$$
delimiter ;

drop procedure if exists FinishInspectionTask;
delimiter $$

CREATE PROCEDURE FinishInspectionTask
	(IN Id int,
	IN ActualFinishDateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `CarInspectionTask`
	SET
	`ActualFinishDateTime` = ActualFinishDateTime,
	`CarInspectionTaskStatus` = 4,
	`ModifyTime` = ModifyTime
	WHERE `CarInspectionTask`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists ScheduleInspectionTask;
delimiter $$

CREATE PROCEDURE ScheduleInspectionTask
	(IN Id int,
	IN ScheduledDateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `CarInspectionTask`
	SET
	`ScheduledDateTime` = ScheduledDateTime,
	`CarInspectionTaskStatus` = 1,
	`ModifyTime` = ModifyTime
	WHERE `CarInspectionTask`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists StartInspectionTask;
delimiter $$

CREATE PROCEDURE StartInspectionTask
	(IN Id int,
	IN ActualStartDateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `CarInspectionTask`
	SET
	`ActualStartDateTime` = ActualStartDateTime,
	`CarInspectionTaskStatus` = 2,
	`ModifyTime` = ModifyTime
	WHERE `CarInspectionTask`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeleteCarInspectionTask;
delimiter $$
create procedure DeleteCarInspectionTask(IN Id INT)
begin

delete from `CarInspectionTask` where `CarInspectionTask`.id = Id;

end$$
delimiter ;

drop procedure if exists GetCarInspectionTaskById	;
delimiter $$


CREATE PROCEDURE GetCarInspectionTaskById(IN Id int)

BEGIN

SELECT * FROM `CarInspectionTask` WHERE `CarInspectionTask`.id = Id;

end$$
delimiter ;

drop procedure if exists GetCarInspectionTaskCollection;
delimiter $$


CREATE PROCEDURE GetCarInspectionTaskCollection()

BEGIN

SELECT * FROM `CarInspectionTask`;

end$$
delimiter ;
