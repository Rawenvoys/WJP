--------------------------------------------------------------------------------------------
-- Create store procedure: P_WJPGetPostListByPostType
--------------------------------------------------------------------------------------------
if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[P_WJPGetPostListByPostType]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)
drop procedure [dbo].[P_WJPGetPostListByPostType]
GO
print 'Create procedure P_WJPGetPostListByPostType';
GO
CREATE PROCEDURE [dbo].[P_WJPGetPostListByPostType]
(
	@PostType INT
)
AS
BEGIN
	
	SET NOCOUNT ON;
	
	SELECT 
		  p.Title
		, p.PostType
		, p.ContentPath
		, p.CreateDate
		, p.ShortURL
		, u.Id AS 'AuthorId'
		, u.DisplayName AS 'AuthorName'
		, i.URL AS 'ImageURL'
	FROM WJPPost p
		INNER JOIN WJPUser u on p.WJPUserId = u.Id 
		LEFT JOIN WJPPostImagePrimary pip WITH(NOLOCK) ON pip.WJPPostId = p.Id
        LEFT JOIN WJPImage i WITH(NOLOCK) ON i.Id = pip.WJPImageId
	WHERE p.PostType = @PostType
		AND p.IsDeleted = 0
		AND p.IsPreview = 0
	ORDER BY p.CreateDateUTC DESC

	IF @@ERROR<>0 GOTO ExecutingError;
	
	--------------------------------------------------------------------------
	-- end of store procedure
	RETURN(0);

	ExecutingError:
	RETURN(99);
END;
GO
--- End Of P_WJPGetPostListByPostType

--------------------------------------------------------------------------------------------
-- Create store procedure: P_WJPGetPageEntryReport
--------------------------------------------------------------------------------------------
if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[P_WJPGetPageEntryReport]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)
drop procedure [dbo].[P_WJPGetPageEntryReport]
GO
print 'Create procedure P_WJPGetPageEntryReport';
GO
CREATE PROCEDURE [dbo].[P_WJPGetPageEntryReport]
(
	@WJPPostId BIGINT = NULL,
	@DateFrom DATETIME = NULL,
	@DateTo DATETIME = NULL,
	@ShowUniqueEntries TINYINT = 0
)
AS
BEGIN
	
	SET NOCOUNT ON;
	
	IF @ShowUniqueEntries = 1 
	BEGIN
		SELECT 
			COUNT(DISTINCT pe.IpAddress) [Entries]
			, CAST(pe.EntryDateUTC AS DATE) [Date]
		FROM WJPPageEntry pe with(nolock) 
			LEFT JOIN WJPPost p with(nolock) on p.Id  = pe.WJPPostId
		WHERE ((@WJPPostId IS NULL AND pe.WJPPostId IS NULL) 
					OR @WJPPostId = pe.WJPPostId)
			AND (@DateFrom IS NULL 
				OR (CAST(pe.EntryDateUTC AS DATE) >= CAST(@DateFrom AS DATE)
					AND CAST(pe.EntryDateUTC AS DATE) <= CAST(@DateTo AS DATE)))
		GROUP BY pe.WJPPostId, CAST(pe.EntryDateUTC AS DATE)
	END
	ELSE
	BEGIN 
		SELECT 
			COUNT(pe.IpAddress) [Entries]
			, CAST(pe.EntryDateUTC AS DATE) [Date]
		FROM WJPPageEntry pe with(nolock) 
			LEFT JOIN WJPPost p with(nolock) on p.Id  = pe.WJPPostId
		WHERE ((@WJPPostId IS NULL AND pe.WJPPostId IS NULL) 
					OR @WJPPostId = pe.WJPPostId)
			AND (@DateFrom IS NULL 
				OR (CAST(pe.EntryDateUTC AS DATE) >= CAST(@DateFrom AS DATE)
					AND CAST(pe.EntryDateUTC AS DATE) <= CAST(@DateTo AS DATE)))
		GROUP BY pe.WJPPostId, CAST(pe.EntryDateUTC AS DATE)
	END

	IF @@ERROR<>0 GOTO ExecutingError;
	
	--------------------------------------------------------------------------
	-- end of store procedure
	RETURN(0);

	ExecutingError:
	RETURN(99);
END;
GO
--- End Of P_WJPGetPageEntryReport

