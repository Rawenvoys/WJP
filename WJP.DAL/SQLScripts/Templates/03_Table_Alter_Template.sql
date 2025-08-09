/*
*
* Begin of Version: VER_U_<conversion, sysname, 0_ASz>
*
*/
IF NOT EXISTS (
	SELECT * 
	FROM _Conversion 
	WHERE Name = 'VER_U_<conversion, sysname, 0_ASz>')
BEGIN
	BEGIN TRY
		BEGIN TRAN VER_U_<conversion, sysname, 0_ASz>;
		PRINT('Begin conversion for version: U_<conversion, sysname, 0_ASz>');
		
		print('Add column <column_name, sysname, MyNewColumn> w tabeli <table_name, sysname, WJPTableName>');
		
		IF NOT EXISTS (SELECT * FROM sysobjects o
			INNER JOIN syscolumns AS c ON c.Id = o.Id
			AND c.Name = '<column_name, sysname, MyNewColumn>'
			WHERE o.XType = 'U' AND o.name = '<table_name, sysname, WJPTableName>'
		)
		BEGIN
			
			ALTER TABLE dbo.<table_name, sysname, WJPTableName> ADD <column_name, sysname, MyNewColumn> <column_type, sysname, DateTime> null;
			
			ALTER TABLE dbo.<table_name, sysname, WJPTableName> SET (LOCK_ESCALATION = TABLE)
		END
			
		-----------------------------------------------------------------------
		-- Add version: <conversion, sysname, 0_0_1_AN>
		INSERT INTO _Conversion (Name, CreateDateUTC)
		VALUES ('VER_U_<conversion, sysname, 0_ASz>', GETUTCDATE())
		PRINT('Success for version: U_<conversion, sysname, 0_ASz>');
		COMMIT TRAN VER_U_<conversion, sysname, 0_ASz>;
	END TRY
	BEGIN CATCH
		PRINT('Error executing conversion for version: U_<conversion, sysname, 0_ASz>');
		ROLLBACK TRAN VER_U_<conversion, sysname, 0_ASz>;
		THROW;
	END CATCH
END

/*
*
*END of Version: VER_U_<conversion, sysname, 0_ASz>
*
*/
