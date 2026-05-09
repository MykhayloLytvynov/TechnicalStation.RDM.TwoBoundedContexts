use orders;

DROP TABLE IF EXISTS `Part`;

CREATE TABLE IF NOT EXISTS `Part`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`Sku` text  NOT NULL,
	`Name` text  NOT NULL,
	`Description` text  NOT NULL,
	`Manufacturer` text  NULL,
	`Category` text  NOT NULL,
	`ReorderThreshold` int  NOT NULL,
	`OptimalStockLevel` int  NOT NULL,
	`IsActive` bit  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddPart	;
delimiter $$

CREATE PROCEDURE  AddPart(
	IN Sku text,
	IN Name text,
	IN Description text,
	IN Manufacturer text,
	IN Category text,
	IN ReorderThreshold int,
	IN OptimalStockLevel int,
	IN IsActive bit,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `Part` (
	`Sku`,
	`Name`,
	`Description`,
	`Manufacturer`,
	`Category`,
	`ReorderThreshold`,
	`OptimalStockLevel`,
	`IsActive`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	Sku,
	Name,
	Description,
	Manufacturer,
	Category,
	ReorderThreshold,
	OptimalStockLevel,
	IsActive,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists ActivatePart;
delimiter $$

CREATE PROCEDURE ActivatePart
	(IN Id int,
	
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Part`
	SET
	`IsActive` = 1,
	`ModifyTime` = ModifyTime
	WHERE `Part`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeactivatePart;
delimiter $$

CREATE PROCEDURE DeactivatePart
	(IN Id int,
	
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Part`
	SET
	`IsActive` = 0,
	`ModifyTime` = ModifyTime
	WHERE `Part`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdatePart	;
delimiter $$

CREATE PROCEDURE  UpdatePart
	(IN Id int,
	IN Name text,
	IN Description text,
	IN Manufacturer text,
	IN Category text,
	IN IsActive bit,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Part`
	SET
	`Name` = Name,
	`Description` = Description,
	`Manufacturer` = Manufacturer,
	`Category` = Category,
	`IsActive` = IsActive,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `Part`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdatePartOptimalStockLevel	;
delimiter $$


CREATE PROCEDURE  `UpdatePartOptimalStockLevel`
(IN Id int,
IN OptimalStockLevel int,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Part`
SET
`OptimalStockLevel` = OptimalStockLevel,
`ModifyTime` = ModifyTime
WHERE `Part`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdatePartReorderThreshold	;
delimiter $$


CREATE PROCEDURE  `UpdatePartReorderThreshold`
(IN Id int,
IN ReorderThreshold int,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Part`
SET
`ReorderThreshold` = ReorderThreshold,
`ModifyTime` = ModifyTime
WHERE `Part`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdatePartSku	;
delimiter $$


CREATE PROCEDURE  `UpdatePartSku`
(IN Id int,
IN Sku text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Part`
SET
`Sku` = Sku,
`ModifyTime` = ModifyTime
WHERE `Part`.id = Id;

end$$
delimiter ;

drop procedure if exists DeletePart;
delimiter $$
create procedure DeletePart(IN Id INT)
begin

delete from `Part` where `Part`.id = Id;

end$$
delimiter ;

drop procedure if exists GetPartById	;
delimiter $$


CREATE PROCEDURE GetPartById(IN Id int)

BEGIN

SELECT * FROM `Part` WHERE `Part`.id = Id;

end$$
delimiter ;

drop procedure if exists GetPartCollection;
delimiter $$


CREATE PROCEDURE GetPartCollection()

BEGIN

SELECT * FROM `Part`;

end$$
delimiter ;

