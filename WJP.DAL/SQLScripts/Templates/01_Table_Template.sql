--------------------------------------------------------------------------------------------
--- WJP<table_name, sysname, TableName>
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJP<table_name, sysname, TableName>' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJP<table_name, sysname, TableName>';
	
	CREATE TABLE [dbo].[WJP<table_name, sysname, TableName>](	
			--[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			--[Id]		UNIQUEIDENTIFIER NOT NULL ROWGUIDCOL DEFAULT NewSequentialId(),	-- PK
			
			-------------------------
			--add columns here !!!!!!
			-------------------------

					
			CONSTRAINT [PK_WJP<table_name, sysname, TableName>] PRIMARY KEY CLUSTERED (Id),
  	) ON [<file_group_name, sysname, Primary>];
END;
--- End of WJP<table_name, sysname, TableName>
--------------------------------------------------------------------------------------------

