use orders;


DROP TABLE IF EXISTS `Supply`;

CREATE TABLE IF NOT EXISTS `Supply`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`SupplierId` int  NOT NULL,
	`ScheduledDeliveryDate` datetime(3)  NOT NULL,
	`ActualDeliveryDate` datetime(3)  NULL,
	`InvoiceNumber` text  NULL,
	`Status` tinyint  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddSupply	;
delimiter $$

CREATE PROCEDURE  AddSupply(
	IN SupplierId int,
	IN ScheduledDeliveryDate datetime(3),
	IN ActualDeliveryDate datetime(3),
	IN InvoiceNumber text,
	IN Status tinyint,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `Supply` (
	`SupplierId`,
	`ScheduledDeliveryDate`,
	`ActualDeliveryDate`,
	`InvoiceNumber`,
	`Status`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	SupplierId,
	ScheduledDeliveryDate,
	ActualDeliveryDate,
	InvoiceNumber,
	Status,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists CancelSupply;
delimiter $$

CREATE PROCEDURE CancelSupply
	(IN Id int,
	
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Supply`
	SET
	`SupplyStatus` = 4,
	`ModifyTime` = ModifyTime
	WHERE `Supply`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists PartiallyReceiveSupply;
delimiter $$

CREATE PROCEDURE PartiallyReceiveSupply
	(IN Id int,
	IN ActualDeliveryDate datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Supply`
	SET
	`ActualDeliveryDate` = ActualDeliveryDate,
	`SupplyStatus` = 2,
	`ModifyTime` = ModifyTime
	WHERE `Supply`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists ReceiveSupply;
delimiter $$

CREATE PROCEDURE ReceiveSupply
	(IN Id int,
	IN ActualDeliveryDate datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Supply`
	SET
	`ActualDeliveryDate` = ActualDeliveryDate,
	`SupplyStatus` = 3,
	`ModifyTime` = ModifyTime
	WHERE `Supply`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists ScheduleSupply;
delimiter $$

CREATE PROCEDURE ScheduleSupply
	(IN Id int,
	IN ScheduledDeliveryDate datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Supply`
	SET
	`ScheduledDeliveryDate` = ScheduledDeliveryDate,
	`SupplyStatus` = 1,
	`ModifyTime` = ModifyTime
	WHERE `Supply`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateSupply	;
delimiter $$

CREATE PROCEDURE  UpdateSupply
	(IN Id int,
	IN SupplierId int,
	IN ScheduledDeliveryDate datetime(3),
	IN ActualDeliveryDate datetime(3),
	IN Status tinyint,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Supply`
	SET
	`SupplierId` = SupplierId,
	`ScheduledDeliveryDate` = ScheduledDeliveryDate,
	`ActualDeliveryDate` = ActualDeliveryDate,
	`Status` = Status,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `Supply`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateSupplyInvoiceNumber	;
delimiter $$


CREATE PROCEDURE  `UpdateSupplyInvoiceNumber`
(IN Id int,
IN InvoiceNumber text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Supply`
SET
`InvoiceNumber` = InvoiceNumber,
`ModifyTime` = ModifyTime
WHERE `Supply`.id = Id;

end$$
delimiter ;

drop procedure if exists DeleteSupply;
delimiter $$
create procedure DeleteSupply(IN Id INT)
begin

delete from `Supply` where `Supply`.id = Id;

end$$
delimiter ;

drop procedure if exists GetSupplyById	;
delimiter $$


CREATE PROCEDURE GetSupplyById(IN Id int)

BEGIN

SELECT * FROM `Supply` WHERE `Supply`.id = Id;

end$$
delimiter ;

drop procedure if exists GetSupplyCollection;
delimiter $$


CREATE PROCEDURE GetSupplyCollection()

BEGIN

SELECT * FROM `Supply`;

end$$
delimiter ;

