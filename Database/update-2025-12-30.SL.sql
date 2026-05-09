use orders;

DROP TABLE IF EXISTS `StockLevel`;

CREATE TABLE IF NOT EXISTS `StockLevel`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`PartId` int  NOT NULL,
	`SupplyItemId` int  NOT NULL,
	`LocationId` int  NOT NULL,
	`QuantityAvailable` int  NOT NULL,
	`QuantityReserved` int  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddStockLevel	;
delimiter $$

CREATE PROCEDURE  AddStockLevel(
	IN PartId int,
	IN SupplyItemId int,
	IN LocationId int,
	IN QuantityAvailable int,
	IN QuantityReserved int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `StockLevel` (
	`PartId`,
	`SupplyItemId`,
	`LocationId`,
	`QuantityAvailable`,
	`QuantityReserved`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	PartId,
	SupplyItemId,
	LocationId,
	QuantityAvailable,
	QuantityReserved,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateStockLevel	;
delimiter $$

CREATE PROCEDURE  UpdateStockLevel
	(IN Id int,
	IN PartId int,
	IN SupplyItemId int,
	IN LocationId int,
	IN QuantityAvailable int,
	IN QuantityReserved int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `StockLevel`
	SET
	`PartId` = PartId,
	`SupplyItemId` = SupplyItemId,
	`LocationId` = LocationId,
	`QuantityAvailable` = QuantityAvailable,
	`QuantityReserved` = QuantityReserved,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `StockLevel`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeleteStockLevel;
delimiter $$
create procedure DeleteStockLevel(IN Id INT)
begin

delete from `StockLevel` where `StockLevel`.id = Id;

end$$
delimiter ;

drop procedure if exists GetStockLevelById	;
delimiter $$


CREATE PROCEDURE GetStockLevelById(IN Id int)

BEGIN

SELECT * FROM `StockLevel` WHERE `StockLevel`.id = Id;

end$$
delimiter ;

drop procedure if exists GetStockLevelCollection;
delimiter $$


CREATE PROCEDURE GetStockLevelCollection()

BEGIN

SELECT * FROM `StockLevel`;

end$$
delimiter ;

