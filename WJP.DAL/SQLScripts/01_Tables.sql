--------------------------------------------------------------------------------------------
--- WJPUser
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPUser' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPUser';
	
	CREATE TABLE [dbo].[WJPUser](	
			[Id] BIGINT IDENTITY(1, 10)	NOT FOR REPLICATION NOT NULL,	 			-- PK
			[Email] NVARCHAR(100) NOT NULL,
			[Password] NVARCHAR(200) NOT NULL,
			[DisplayName] NVARCHAR(50) NOT NULL,
			[Role] TINYINT NOT NULL CONSTRAINT DF_WJPUser_Role DEFAULT(1),
			[CreateDateUTC] DATETIME2(7) NOT NULL,
					
			CONSTRAINT [PK_WJPUser] PRIMARY KEY CLUSTERED (Id),
  	) ON [Primary];
END;
--- End of WJPUser
--------------------------------------------------------------------------------------------

--------------------------------------------------------------------------------------------
--- WJPPost
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPPost' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPPost';
	
	CREATE TABLE [dbo].[WJPPost](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			[Title] NVARCHAR(200) NOT NULL,
			[PostType] TINYINT NOT NULL,
			[WJPUserId] BIGINT NOT NULL, --FK,
			[ContentPath] NVARCHAR(200) NOT NULL,
			[CreateDate] DATETIME2(7) NOT NULL,
			[CreateDateUTC] DATETIME2(7) NOT NULL,
			[ShortURL] NVARCHAR(100) NOT NULL,
			[IsDeleted] BIT NOT NULL CONSTRAINT DF_WJPPost_IsDeleted DEFAULT(0),
					
			CONSTRAINT [PK_WJPPost] PRIMARY KEY CLUSTERED (Id),
			CONSTRAINT [FK_WJPPost_WJPUser] FOREIGN KEY([WJPUserId]) REFERENCES [dbo].[WJPUser] ([Id])
  	) ON [Primary];
END;
--- End of WJPPost
--------------------------------------------------------------------------------------------


--------------------------------------------------------------------------------------------
--- WJPMessage
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPMessage' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPMessage';
	
	CREATE TABLE [dbo].[WJPMessage](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			[Name] NVARCHAR(50) NOT NULL,
			[Email] NVARCHAR(100) NOT NULL,
			[Content] NVARCHAR(4000) NOT NULL,
			[CreateDate] DATETIME2 NOT NULL,
			[CreateDateUTC] DATETIME2 NOT NULL,
					
			CONSTRAINT [PK_WJPMessage] PRIMARY KEY CLUSTERED (Id),
  	) ON [Primary];
END;
--- End of WJPMessage
--------------------------------------------------------------------------------------------


--------------------------------------------------------------------------------------------
--- WJPSubscriber
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPSubscriber' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPSubscriber';
	
	CREATE TABLE [dbo].[WJPSubscriber](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			[Email] NVARCHAR(100) NOT NULL,
			[CreateDate] DATETIME NOT NULL,
			[CreateDateUTC] DATETIME2 NOT NULL, 
					
			CONSTRAINT [PK_WJPSubscriber] PRIMARY KEY CLUSTERED (Id),
  	) ON [Primary];
END;
--- End of WJPSubscriber
--------------------------------------------------------------------------------------------


--------------------------------------------------------------------------------------------
--- WJPImage
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPImage' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPImage';
	
	CREATE TABLE [dbo].[WJPImage](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			[CreateDate] DATETIME2(7) NOT NULL,
			[CreateDateUTC] DATETIME2(7) NOT NULL,
			[URL] NVARCHAR(250) NOT NULL

			CONSTRAINT [PK_WJPImage] PRIMARY KEY CLUSTERED ([Id]),
  	) ON [Primary];
END;
--- End of WJPImage
--------------------------------------------------------------------------------------------


--------------------------------------------------------------------------------------------
--- WJPPostImage
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPPostImage' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPPostImage';
	
	CREATE TABLE [dbo].[WJPPostImage](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			[WJPPostId] BIGINT NOT NULL,
			[WJPImageId] BIGINT NOT NULL

			CONSTRAINT [PK_WJPPostImage] PRIMARY KEY CLUSTERED ([Id]),
			CONSTRAINT [FK_WJPPostImage_WJPPost] FOREIGN KEY([WJPPostId]) REFERENCES [dbo].[WJPPost] ([Id]),
			CONSTRAINT [FK_WJPPostImage_WJPImage] FOREIGN KEY([WJPImageId]) REFERENCES [dbo].[WJPImage] ([Id])
  	) ON [Primary];
END;
--- End of WJPPostImage
--------------------------------------------------------------------------------------------


--------------------------------------------------------------------------------------------
--- WJPPostImagePrimary
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPPostImagePrimary' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPPostImagePrimary';
	
	CREATE TABLE [dbo].[WJPPostImagePrimary](	
			[WJPPostId]	BIGINT NOT NULL,		-- PK
			[WJPImageId] BIGINT NOT NULL

			CONSTRAINT [PK_WJPPostImagePrimary] PRIMARY KEY CLUSTERED ([WJPPostId]),
			CONSTRAINT [FK_WJPPostImagePrimary_WJPPost] FOREIGN KEY([WJPPostId]) REFERENCES [dbo].[WJPPost] ([Id]),
			CONSTRAINT [FK_WJPPostImagePrimary_WJPImage] FOREIGN KEY([WJPImageId]) REFERENCES [dbo].[WJPImage] ([Id])
  	) ON [Primary];
END;
--- End of WJPPostImagePrimary
--------------------------------------------------------------------------------------------

--------------------------------------------------------------------------------------------
--- WJPPageEntry
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='WJPPageEntry' and table_type='BASE TABLE')
BEGIN
	Print 'Create table WJPPageEntry';
	
	CREATE TABLE [dbo].[WJPPageEntry](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 -- PK
			[IpAddress] NVARCHAR(50) NOT NULL,
			[EntryDateUTC] DATETIME2(7) NOT NULL,
			[WJPPostId] BIGINT NULL, --FK
					
			CONSTRAINT [PK_WJPPageEntry] PRIMARY KEY CLUSTERED (Id),
			CONSTRAINT [FK_WJPPageEntry_WJPPost] FOREIGN KEY([WJPPostId]) REFERENCES [dbo].[WJPPost] ([Id])
  	) ON [Primary];
END;
--- End of WJPPageEntry
--------------------------------------------------------------------------------------------

--------------------------------------------------------------------------------------------
--- _Conversion
--------------------------------------------------------------------------------------------
IF db_name()<>'master' and
   not exists (	select * from information_schema.tables
		where table_name='_Conversion' and table_type='BASE TABLE')
BEGIN
	Print 'Create table _Conversion';
	
	CREATE TABLE [dbo].[_Conversion](	
			[Id]		BIGINT IDENTITY(1, 10)		NOT FOR REPLICATION NOT NULL,	 			-- PK
			[Name] NVARCHAR(200) NOT NULL,
			[CreateDateUTC] DATETIME2 NOT NULL
					
			CONSTRAINT [PK__Conversion] PRIMARY KEY CLUSTERED (Id),
  	) ON [Primary];
END;
--- End of _Conversion
--------------------------------------------------------------------------------------------



