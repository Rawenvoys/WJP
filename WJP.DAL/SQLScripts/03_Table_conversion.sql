/*
*
* Begin of Version: VER_U_1_LW
*
*/
IF NOT EXISTS (
	SELECT * 
	FROM _Conversion 
	WHERE Name = 'VER_U_1_LW')
BEGIN
	BEGIN TRY
		BEGIN TRAN VER_U_1_LW;
		PRINT('Begin conversion for version: U_1_LW');
		
		print('Add column IsPreview w tabeli WJPPost');
		
		IF NOT EXISTS (SELECT * FROM sysobjects o
			INNER JOIN syscolumns AS c ON c.Id = o.Id
			AND c.Name = 'IsPreview'
			WHERE o.XType = 'U' AND o.name = 'WJPPost'
		)
		BEGIN
			
			ALTER TABLE dbo.WJPPost ADD IsPreview TINYINT CONSTRAINT DF_IsPreview_WJPPost DEFAULT(0) NOT NULL;
			
			ALTER TABLE dbo.WJPPost SET (LOCK_ESCALATION = TABLE)
		END
			
		-----------------------------------------------------------------------
		-- Add version: 1_LW
		INSERT INTO _Conversion (Name, CreateDateUTC)
		VALUES ('VER_U_1_LW', GETUTCDATE())
		PRINT('Success for version: U_1_LW');
		COMMIT TRAN VER_U_1_LW;
	END TRY
	BEGIN CATCH
		PRINT('Error executing conversion for version: U_1_LW');
		ROLLBACK TRAN VER_U_1_LW;
		THROW;
	END CATCH
END

/*
*
*END of Version: VER_U_1_LW
*
*/
