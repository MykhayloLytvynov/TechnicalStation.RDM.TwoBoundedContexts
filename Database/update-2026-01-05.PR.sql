use orders;

DROP TABLE IF EXISTS `PartReservation`;

CREATE TABLE IF NOT EXISTS `PartReservation`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`StockLevelId` int  NOT NULL,
	`PartId` int  NOT NULL,
	`WorkId` int  NOT NULL,
	`Quantity` int  NOT NULL,
	`Status` tinyint  NOT NULL,
	`ReservedAt` datetime(3)  NOT NULL,
	`ReservedUntil` datetime(3)  NOT NULL,
	`WorkerId` int  NOT NULL,
	`ReleasedAt` datetime(3)  NULL,
	`ConsumedAt` datetime(3)  NULL,
	`Description` text  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddPartReservation	;
delimiter $$

CREATE PROCEDURE  AddPartReservation(
	IN StockLevelId int,
	IN PartId int,
	IN WorkId int,
	IN Quantity int,
	IN Status tinyint,
	IN ReservedAt datetime(3),
	IN ReservedUntil datetime(3),
	IN WorkerId int,
	IN ReleasedAt datetime(3),
	IN ConsumedAt datetime(3),
	IN Description text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `PartReservation` (
	`StockLevelId`,
	`PartId`,
	`WorkId`,
	`Quantity`,
	`Status`,
	`ReservedAt`,
	`ReservedUntil`,
	`WorkerId`,
	`ReleasedAt`,
	`ConsumedAt`,
	`Description`,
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
	ReservedAt,
	ReservedUntil,
	WorkerId,
	ReleasedAt,
	ConsumedAt,
	Description,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists AssignToWorkPartReservation;
delimiter $$

CREATE PROCEDURE AssignToWorkPartReservation
	(IN Id int,
	IN workId int,
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartReservation`
	SET
	`WorkId` = workId,
	`ModifyTime` = ModifyTime
	WHERE `PartReservation`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists ConsumePartReservation;
delimiter $$

CREATE PROCEDURE ConsumePartReservation
	(IN Id int,
	IN consumedQuantity int, IN consumedAt datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartReservation`
	SET
	`Quantity` = Quantity - consumedQuantity,`ConsumedAt` = consumedAt,
	`ModifyTime` = ModifyTime
	WHERE `PartReservation`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists MarkAsExpiredPartReservation;
delimiter $$

CREATE PROCEDURE MarkAsExpiredPartReservation
	(IN Id int,
	
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartReservation`
	SET
	`Status` = 3,
	`ModifyTime` = ModifyTime
	WHERE `PartReservation`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdatePartReservation	;
delimiter $$

CREATE PROCEDURE  UpdatePartReservation
	(IN Id int,
	IN StockLevelId int,
	IN PartId int,
	IN WorkId int,
	IN Quantity int,
	IN Status tinyint,
	IN ReservedAt datetime(3),
	IN ReservedUntil datetime(3),
	IN WorkerId int,
	IN ReleasedAt datetime(3),
	IN ConsumedAt datetime(3),
	IN Description text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartReservation`
	SET
	`StockLevelId` = StockLevelId,
	`PartId` = PartId,
	`WorkId` = WorkId,
	`Quantity` = Quantity,
	`Status` = Status,
	`ReservedAt` = ReservedAt,
	`ReservedUntil` = ReservedUntil,
	`WorkerId` = WorkerId,
	`ReleasedAt` = ReleasedAt,
	`ConsumedAt` = ConsumedAt,
	`Description` = Description,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `PartReservation`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists ReleasePartReservation;
delimiter $$

CREATE PROCEDURE ReleasePartReservation
	(IN Id int,
	IN releasedQuantity int, IN releasedAt datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `PartReservation`
	SET
	`Quantity` = Quantity - releasedQuantity,`ReleasedAt` = releasedAt,
	`ModifyTime` = ModifyTime
	WHERE `PartReservation`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists DeletePartReservation;
delimiter $$
create procedure DeletePartReservation(IN Id INT)
begin

delete from `PartReservation` where `PartReservation`.id = Id;

end$$
delimiter ;

drop procedure if exists GetPartReservationById	;
delimiter $$


CREATE PROCEDURE GetPartReservationById(IN Id int)

BEGIN

SELECT * FROM `PartReservation` WHERE `PartReservation`.id = Id;

end$$
delimiter ;

drop procedure if exists GetPartReservationCollection;
delimiter $$


CREATE PROCEDURE GetPartReservationCollection()

BEGIN

SELECT * FROM `PartReservation`;

end$$
delimiter ;

