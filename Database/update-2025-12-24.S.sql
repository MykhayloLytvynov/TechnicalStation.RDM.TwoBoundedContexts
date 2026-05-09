use orders;

DROP TABLE IF EXISTS `Supplier`;

CREATE TABLE IF NOT EXISTS `Supplier`(
	id int PRIMARY KEY AUTO_INCREMENT NOT NULL,
	`Name` text  NOT NULL,
	`ContactPerson` text  NOT NULL,
	`PhoneNumber` text  NOT NULL,
	`Address` text  NOT NULL,
	`Email` text  NOT NULL,
	`Website` text  NULL,
	`IsActive` bit  NOT NULL,
	`CreateTime` datetime(3)  NOT NULL,
	`ModifyTime` datetime(3)  NOT NULL
)ENGINE=INNODB;

drop procedure if exists AddSupplier	;
delimiter $$

CREATE PROCEDURE  AddSupplier(
	IN Name text,
	IN ContactPerson text,
	IN PhoneNumber text,
	IN Address text,
	IN Email text,
	IN Website text,
	IN IsActive bit,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3),
	OUT Id int)
	
	BEGIN
	
	INSERT INTO `Supplier` (
	`Name`,
	`ContactPerson`,
	`PhoneNumber`,
	`Address`,
	`Email`,
	`Website`,
	`IsActive`,
	`CreateTime`,
	`ModifyTime`
	)
	VALUES
	(
	Name,
	ContactPerson,
	PhoneNumber,
	Address,
	Email,
	Website,
	IsActive,
	CreateTime,
	ModifyTime
	);
	
	set Id = last_insert_id();
	
end$$
delimiter ;

drop procedure if exists UpdateSupplier	;
delimiter $$

CREATE PROCEDURE  UpdateSupplier
	(IN Id int,
	IN Name text,
	IN ContactPerson text,
	IN CreateTime datetime(3),
	IN ModifyTime datetime(3))
	
	BEGIN
	
	UPDATE `Supplier`
	SET
	`Name` = Name,
	`ContactPerson` = ContactPerson,
	`CreateTime` = CreateTime,
	`ModifyTime` = ModifyTime
	WHERE `Supplier`.`Id` = Id;
	
end$$
delimiter ;

drop procedure if exists UpdateSupplierAddress	;
delimiter $$


CREATE PROCEDURE  `UpdateSupplierAddress`
(IN Id int,
IN Address text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Supplier`
SET
`Address` = Address,
`ModifyTime` = ModifyTime
WHERE `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdateSupplierEmail	;
delimiter $$


CREATE PROCEDURE  `UpdateSupplierEmail`
(IN Id int,
IN Email text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Supplier`
SET
`Email` = Email,
`ModifyTime` = ModifyTime
WHERE `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdateSupplierIsActive	;
delimiter $$


CREATE PROCEDURE  `UpdateSupplierIsActive`
(IN Id int,
IN IsActive bit,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Supplier`
SET
`IsActive` = IsActive,
`ModifyTime` = ModifyTime
WHERE `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdateSupplierPhoneNumber	;
delimiter $$


CREATE PROCEDURE  `UpdateSupplierPhoneNumber`
(IN Id int,
IN PhoneNumber text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Supplier`
SET
`PhoneNumber` = PhoneNumber,
`ModifyTime` = ModifyTime
WHERE `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists UpdateSupplierWebsite	;
delimiter $$


CREATE PROCEDURE  `UpdateSupplierWebsite`
(IN Id int,
IN Website text,
IN ModifyTime datetime(3))

BEGIN

UPDATE `Supplier`
SET
`Website` = Website,
`ModifyTime` = ModifyTime
WHERE `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists DeleteSupplier;
delimiter $$
create procedure DeleteSupplier(IN Id INT)
begin

delete from `Supplier` where `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists GetSupplierById	;
delimiter $$


CREATE PROCEDURE GetSupplierById(IN Id int)

BEGIN

SELECT * FROM `Supplier` WHERE `Supplier`.id = Id;

end$$
delimiter ;

drop procedure if exists GetSupplierCollection;
delimiter $$


CREATE PROCEDURE GetSupplierCollection()

BEGIN

SELECT * FROM `Supplier`;

end$$
delimiter ;

