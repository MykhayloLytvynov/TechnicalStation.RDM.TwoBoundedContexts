use orders;

DROP TABLE IF EXISTS `PartConsumption`;

CREATE TABLE IF NOT EXISTS `PartConsumption`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`StockLevelId` int  NOT NULL,
	`PartId` int  NOT NULL,
	`WorkId` int  NOT NULL,
	`Quantity` int  NOT NULL,
	`Status` tinyint  NOT NULL,
	`PartReservationId` int  NOT NULL,
	`WorkerId` int  NOT NULL,
	`ConsumedAt` datetime(3)  NOT NULL,
	`ConfirmedAt` datetime(3)  NULL,
	`UnitCost` decimal(18,5)  NOT NULL,
	`Notes` text  NOT NULL,
	`InventoryTransactionId` int  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddPartConsumption	;
delimiter $$

CREATE PROCEDURE  AddPartConsumption(
	IN StockLevelId int,
	IN PartId int,
	IN WorkId int,
	IN Quantity int,
	IN Status tinyint,
	IN PartReservationId int,
	IN WorkerId int,
	IN ConsumedAt datetime(3),
	IN ConfirmedAt datetime(3),
	IN UnitCost decimal(18,5),
	IN Notes text,
	IN InventoryTransactionId int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `PartConsumption` (
	`StockLevelId`,
	`PartId`,
	`WorkId`,
	`Quantity`,
	`Status`,
	`PartReservationId`,
	`WorkerId`,
	`ConsumedAt`,
	`ConfirmedAt`,
	`UnitCost`,
	`Notes`,
	`InventoryTransactionId`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	StockLevelId,
	PartId,
	WorkId,
	Quantity,
	Status,
	PartReservationId,
	WorkerId,
	ConsumedAt,
	ConfirmedAt,
	UnitCost,
	Notes,
	InventoryTransactionId,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists ConfirmPartConsumption;
delimiter $$

CREATE PROCEDURE ConfirmPartConsumption
	(IN Id int,
	IN confirmedAt datetime(3), IN inventoryTransactionId int,
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartConsumption`
	SET
	`Status` = 1,`ConfirmedAt` = confirmedAt,`InventoryTransactionId` = inventoryTransactionId,
	`ModifyTime` = ModifyTime
	WHERE `PartConsumption`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists MarkAsFailedPartConsumption;
delimiter $$

CREATE PROCEDURE MarkAsFailedPartConsumption
	(IN Id int,
	IN failureReason text,
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartConsumption`
	SET
	`Status` = 3,`Notes` = Notes + failureReason,
	`ModifyTime` = ModifyTime
	WHERE `PartConsumption`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdatePartConsumption	;
delimiter $$

CREATE PROCEDURE  UpdatePartConsumption
	(IN Id int,
	IN StockLevelId int,
	IN PartId int,
	IN WorkId int,
	IN Quantity int,
	IN Status tinyint,
	IN PartReservationId int,
	IN WorkerId int,
	IN ConsumedAt datetime(3),
	IN ConfirmedAt datetime(3),
	IN UnitCost decimal(18,5),
	IN Notes text,
	IN InventoryTransactionId int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartConsumption`
	SET
	`StockLevelId` = StockLevelId,
	`PartId` = PartId,
	`WorkId` = WorkId,
	`Quantity` = Quantity,
	`Status` = Status,
	`PartReservationId` = PartReservationId,
	`WorkerId` = WorkerId,
	`ConsumedAt` = ConsumedAt,
	`ConfirmedAt` = ConfirmedAt,
	`UnitCost` = UnitCost,
	`Notes` = Notes,
	`InventoryTransactionId` = InventoryTransactionId,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `PartConsumption`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeletePartConsumption;
delimiter $$
create procedure DeletePartConsumption(IN Id INT)
begin

delete from `PartConsumption` where `PartConsumption`.id = Id;

end$$
delimiter ;

drop procedure if exists GetPartConsumptionById	;
delimiter $$


CREATE PROCEDURE GetPartConsumptionById(IN Id int)

BEGIN

SELECT * FROM `PartConsumption` WHERE `PartConsumption`.id = Id;

end$$
delimiter ;

drop procedure if exists GetPartConsumptionCollection;
delimiter $$


CREATE PROCEDURE GetPartConsumptionCollection()

BEGIN

SELECT * FROM `PartConsumption`;

end$$
delimiter ;

