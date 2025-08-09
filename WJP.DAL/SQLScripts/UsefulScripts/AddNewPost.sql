DECLARE @UtcNow DATETIME2,
@GmtNow DATETIME2,
@ShortUrl NVARCHAR(100),
@ContentPath NVARCHAR(200),
@Title NVARCHAR(200)


SET @UtcNow = GETUTCDATE();
SET @GmtNow = DATEADD(hour, 1, @UtcNow);

SET @Title = N'<title, sysname, Title>';
SET @ShortUrl = '<short_url, sysname, ShortUrl>';
SET @ContentPath = 'PostContents\<short_url, sysname, ShortUrl>.html';

INSERT INTO WJPPost 
VALUES(@Title, 1,1,@ContentPath,@GmtNow, @UtcNow, @ShortUrl, 0, 0)