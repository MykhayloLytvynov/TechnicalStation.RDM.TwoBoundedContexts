use orders;

DROP TABLE IF EXISTS `CarInspectionFinding`;

CREATE TABLE IF NOT EXISTS `CarInspectionFinding`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`CarInspectionTaskId` int  NOT NULL,
	`Component` text  NOT NULL,
	`ComponentCondition` tinyint  NOT NULL,
	`Notes` text  NOT NULL,
	`Measurements` text  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddCarInspectionFinding	;
delimiter $$

CREATE PROCEDURE  AddCarInspectionFinding(
	IN CarInspectionTaskId int,
	IN Component text,
	IN ComponentCondition tinyint,
	IN Notes text,
	IN Measurements text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `CarInspectionFinding` (
	`CarInspectionTaskId`,
	`Component`,
	`ComponentCondition`,
	`Notes`,
	`Measurements`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	CarInspectionTaskId,
	Component,
	ComponentCondition,
	Notes,
	Measurements,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateCarInspectionFinding	;
delimiter $$

CREATE PROCEDURE  UpdateCarInspectionFinding
	(IN Id int,
	IN CarInspectionTaskId int,
	IN Component text,
	IN ComponentCondition tinyint,
	IN Notes text,
	IN Measurements text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `CarInspectionFinding`
	SET
	`CarInspectionTaskId` = CarInspectionTaskId,
	`Component` = Component,
	`ComponentCondition` = ComponentCondition,
	`Notes` = Notes,
	`Measurements` = Measurements,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `CarInspectionFinding`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeleteCarInspectionFinding;
delimiter $$
create procedure DeleteCarInspectionFinding(IN Id INT)
begin

delete from `CarInspectionFinding` where `CarInspectionFinding`.id = Id;

end$$
delimiter ;

drop procedure if exists GetCarInspectionFindingById	;
delimiter $$


CREATE PROCEDURE GetCarInspectionFindingById(IN Id int)

BEGIN

SELECT * FROM `CarInspectionFinding` WHERE `CarInspectionFinding`.id = Id;

end$$
delimiter ;

drop procedure if exists GetCarInspectionFindingCollection;
delimiter $$


CREATE PROCEDURE GetCarInspectionFindingCollection()

BEGIN

SELECT * FROM `CarInspectionFinding`;

end$$
delimiter ;

drop procedure if exists GetCarInspectionFindingCollectionByCarInspectionTaskId;
delimiter $$


CREATE PROCEDURE GetCarInspectionFindingCollectionByCarInspectionTaskId(IN CarInspectionTaskId int)

BEGIN

SELECT * FROM `CarInspectionFinding` WHERE `CarInspectionFinding`.`CarInspectionTaskId` = CarInspectionTaskId;

end$$
delimiter ;

