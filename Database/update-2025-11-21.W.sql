use orders;

SET @dbname = DATABASE();
SET @tablename = "Work";
SET @columnname = "Status";
SET @columntype = " smallint;";
SET @preparedStatement = (SELECT IF(
  (
    SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
    WHERE
      (table_name = @tablename)
      AND (table_schema = @dbname)
      AND (column_name = @columnname)
  ) > 0,
  "SELECT 1",
  CONCAT("ALTER TABLE ", @tablename, " ADD ", @columnname, @columntype)
));
PREPARE alterIfNotExists FROM @preparedStatement;
EXECUTE alterIfNotExists;
DEALLOCATE PREPARE alterIfNotExists;

drop procedure if exists UpdateWork	;	
delimiter $$

CREATE PROCEDURE  UpdateWork
		(IN Id int,
		IN OrderId int,
		IN WorkerId int,
		IN StartDate datetime(3),
		IN FinishDate datetime(3),
		IN Cost double,
		IN SupplyExpenses double,
		IN WorkExpenses double,
		IN Description text,
		IN Notes text,
		IN ModifyTime datetime(3),
		IN Status smallint)

BEGIN

	UPDATE `Work`
	SET 
	`OrderId` = OrderId,
	`WorkerId` = WorkerId,
	`StartDate` = StartDate,
	`FinishDate` = FinishDate,
	`Cost` = Cost,
	`SupplyExpenses` = SupplyExpenses,
	`WorkExpenses` = WorkExpenses,
	`Description` = Description,
	`Notes` = Notes,
	`ModifyTime` = ModifyTime,
	`Status` = Status
	WHERE `Work`.`Id` = Id;	

end$$
delimiter ;
