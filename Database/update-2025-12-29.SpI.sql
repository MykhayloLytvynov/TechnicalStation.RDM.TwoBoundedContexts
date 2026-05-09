use orders;

DROP TABLE IF EXISTS `SupplyItem`;

CREATE TABLE IF NOT EXISTS `SupplyItem`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`SupplyId` int  NOT NULL,
	`PartId` int  NOT NULL,
	`Quantity` int  NOT NULL,
	`UnitCost` decimal(18,5)  NOT NULL,
	`SellingPrice` decimal(18,5)  NOT NULL,
	`BatchNumber` text  NOT NULL,
	`ManufactureDate` datetime(3)  NOT NULL,
	`ExpiryDate` datetime(3)  NOT NULL,
	`QuantityReceived` int  NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddSupplyItem	;
delimiter $$

CREATE PROCEDURE  AddSupplyItem(
	IN SupplyId int,
	IN PartId int,
	IN Quantity int,
	IN UnitCost decimal(18,5),
	IN SellingPrice decimal(18,5),
	IN BatchNumber text,
	IN ManufactureDate datetime(3),
	IN ExpiryDate datetime(3),
	IN QuantityReceived int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `SupplyItem` (
	`SupplyId`,
	`PartId`,
	`Quantity`,
	`UnitCost`,
	`SellingPrice`,
	`BatchNumber`,
	`ManufactureDate`,
	`ExpiryDate`,
	`QuantityReceived`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	SupplyId,
	PartId,
	Quantity,
	UnitCost,
	SellingPrice,
	BatchNumber,
	ManufactureDate,
	ExpiryDate,
	QuantityReceived,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateSupplyItem	;
delimiter $$

CREATE PROCEDURE  UpdateSupplyItem
	(IN Id int,
	IN SupplyId int,
	IN PartId int,
	IN Quantity int,
	IN UnitCost decimal(18,5),
	IN SellingPrice decimal(18,5),
	IN BatchNumber text,
	IN ManufactureDate datetime(3),
	IN ExpiryDate datetime(3),
	IN QuantityReceived int,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `SupplyItem`
	SET
	`SupplyId` = SupplyId,
	`PartId` = PartId,
	`Quantity` = Quantity,
	`UnitCost` = UnitCost,
	`SellingPrice` = SellingPrice,
	`BatchNumber` = BatchNumber,
	`ManufactureDate` = ManufactureDate,
	`ExpiryDate` = ExpiryDate,
	`QuantityReceived` = QuantityReceived,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `SupplyItem`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeleteSupplyItem;
delimiter $$
create procedure DeleteSupplyItem(IN Id INT)
begin

delete from `SupplyItem` where `SupplyItem`.id = Id;

end$$
delimiter ;

drop procedure if exists GetSupplyItemById	;
delimiter $$


CREATE PROCEDURE GetSupplyItemById(IN Id int)

BEGIN

SELECT * FROM `SupplyItem` WHERE `SupplyItem`.id = Id;

end$$
delimiter ;

drop procedure if exists GetSupplyItemCollection;
delimiter $$


CREATE PROCEDURE GetSupplyItemCollection()

BEGIN

SELECT * FROM `SupplyItem`;

end$$
delimiter ;

drop procedure if exists GetSupplyItemCollectionBySupplyId;
delimiter $$


CREATE PROCEDURE GetSupplyItemCollectionBySupplyId(IN SupplyId int)

BEGIN

SELECT * FROM `SupplyItem` WHERE `SupplyItem`.`SupplyId` = SupplyId;

end$$
delimiter ;

