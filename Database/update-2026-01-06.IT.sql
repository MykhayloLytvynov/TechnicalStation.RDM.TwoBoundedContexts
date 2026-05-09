use orders;

DROP TABLE IF EXISTS `InventoryTransaction`;

CREATE TABLE IF NOT EXISTS `InventoryTransaction`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`TransactionType` tinyint  NOT NULL,
	`TransactionStatus` tinyint  NOT NULL,
	`ReversedTransactionId` int  NULL,
	`StockLevelId` int  NOT NULL,
	`Quantity` int  NOT NULL,
	`WorkId` int  NULL,
	`TransactionDate` datetime(3)  NOT NULL,
	`UnitCost` decimal(18,5)  NOT NULL,
	`Notes` text  NOT NULL,
	`WorkerId` int  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddInventoryTransaction	;
delimiter $$

CREATE PROCEDURE  AddInventoryTransaction(
	IN TransactionType tinyint,
	IN TransactionStatus tinyint,
	IN ReversedTransactionId int,
	IN StockLevelId int,
	IN Quantity int,
	IN WorkId int,
	IN TransactionDate datetime(3),
	IN UnitCost decimal(18,5),
	IN Notes text,
	IN WorkerId int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `InventoryTransaction` (
	`TransactionType`,
	`TransactionStatus`,
	`ReversedTransactionId`,
	`StockLevelId`,
	`Quantity`,
	`WorkId`,
	`TransactionDate`,
	`UnitCost`,
	`Notes`,
	`WorkerId`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	TransactionType,
	TransactionStatus,
	ReversedTransactionId,
	StockLevelId,
	Quantity,
	WorkId,
	TransactionDate,
	UnitCost,
	Notes,
	WorkerId,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateInventoryTransaction	;
delimiter $$

CREATE PROCEDURE  UpdateInventoryTransaction
	(IN Id int,
	IN TransactionType tinyint,
	IN TransactionStatus tinyint,
	IN ReversedTransactionId int,
	IN StockLevelId int,
	IN Quantity int,
	IN WorkId int,
	IN TransactionDate datetime(3),
	IN UnitCost decimal(18,5),
	IN Notes text,
	IN WorkerId int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `InventoryTransaction`
	SET
	`TransactionType` = TransactionType,
	`TransactionStatus` = TransactionStatus,
	`ReversedTransactionId` = ReversedTransactionId,
	`StockLevelId` = StockLevelId,
	`Quantity` = Quantity,
	`WorkId` = WorkId,
	`TransactionDate` = TransactionDate,
	`UnitCost` = UnitCost,
	`Notes` = Notes,
	`WorkerId` = WorkerId,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `InventoryTransaction`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists LinkToWorkInventoryTransaction;
delimiter $$

CREATE PROCEDURE LinkToWorkInventoryTransaction
	(IN Id int,
	IN workId int,
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `InventoryTransaction`
	SET
	`WorkId` = workId,
	`ModifyTime` = ModifyTime
	WHERE `InventoryTransaction`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists MarkAsFailedInventoryTransaction;
delimiter $$

CREATE PROCEDURE MarkAsFailedInventoryTransaction
	(IN Id int,
	IN failureReason text,
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `InventoryTransaction`
	SET
	`TransactionStatus` = 2,
	`ModifyTime` = ModifyTime
	WHERE `InventoryTransaction`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists ReverseInventoryTransaction;
delimiter $$

CREATE PROCEDURE ReverseInventoryTransaction
	(IN Id int,
	IN reversingTransactionId int, IN reason text, IN reversedAt datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `InventoryTransaction`
	SET
	`TransactionStatus` = 1,`ReversedTransactionId` = reversingTransactionId,
	`ModifyTime` = ModifyTime
	WHERE `InventoryTransaction`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeleteInventoryTransaction;
delimiter $$
create procedure DeleteInventoryTransaction(IN Id INT)
begin

delete from `InventoryTransaction` where `InventoryTransaction`.id = Id;

end$$
delimiter ;

drop procedure if exists GetInventoryTransactionById	;
delimiter $$


CREATE PROCEDURE GetInventoryTransactionById(IN Id int)

BEGIN

SELECT * FROM `InventoryTransaction` WHERE `InventoryTransaction`.id = Id;

end$$
delimiter ;

drop procedure if exists GetInventoryTransactionCollection;
delimiter $$


CREATE PROCEDURE GetInventoryTransactionCollection()

BEGIN

SELECT * FROM `InventoryTransaction`;

end$$
delimiter ;

