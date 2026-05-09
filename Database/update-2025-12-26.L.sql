use orders;

DROP TABLE IF EXISTS `Location`;

CREATE TABLE IF NOT EXISTS `Location`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`Code` text  NOT NULL,
	`Name` text  NOT NULL,
	`Description` text  NOT NULL,
	`LocationType` tinyint  NOT NULL,
	`Address` text  NULL,
	`IsActive` bit  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddLocation	;
delimiter $$

CREATE PROCEDURE  AddLocation(
	IN Code text,
	IN Name text,
	IN Description text,
	IN LocationType tinyint,
	IN Address text,
	IN IsActive bit,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `Location` (
	`Code`,
	`Name`,
	`Description`,
	`LocationType`,
	`Address`,
	`IsActive`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	Code,
	Name,
	Description,
	LocationType,
	Address,
	IsActive,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists ActivateLocation;
delimiter $$

CREATE PROCEDURE ActivateLocation
	(IN Id int,
	
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Location`
	SET
	`IsActive` = 1,
	`ModifyTime` = ModifyTime
	WHERE `Location`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeactivateLocation;
delimiter $$

CREATE PROCEDURE DeactivateLocation
	(IN Id int,
	
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Location`
	SET
	`IsActive` = 0,
	`ModifyTime` = ModifyTime
	WHERE `Location`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateLocation	;
delimiter $$

CREATE PROCEDURE  UpdateLocation
	(IN Id int,
	IN Name text,
	IN Description text,
	IN LocationType tinyint,
	IN Address text,
	IN IsActive bit,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Location`
	SET
	`Name` = Name,
	`Description` = Description,
	`LocationType` = LocationType,
	`Address` = Address,
	`IsActive` = IsActive,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `Location`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateLocationCode	;
delimiter $$


CREATE PROCEDURE  `UpdateLocationCode`
(IN Id int,
IN Code text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Location`
SET
`Code` = Code,
`ModifyTime` = ModifyTime
WHERE `Location`.id = Id;

end$$
delimiter ;

drop procedure if exists DeleteLocation;
delimiter $$
create procedure DeleteLocation(IN Id INT)
begin

delete from `Location` where `Location`.id = Id;

end$$
delimiter ;

drop procedure if exists GetLocationById	;
delimiter $$


CREATE PROCEDURE GetLocationById(IN Id int)

BEGIN

SELECT * FROM `Location` WHERE `Location`.id = Id;

end$$
delimiter ;

drop procedure if exists GetLocationCollection;
delimiter $$


CREATE PROCEDURE GetLocationCollection()

BEGIN

SELECT * FROM `Location`;

end$$
delimiter ;

