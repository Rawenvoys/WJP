DECLARE @UtcNow DATETIME2
SET @UtcNow = GETUTCDATE()

DECLARE @DateFrom DATE = CAST(DATEADD(day, -7, @UtcNow) AS DATE)
DECLARE @DateTo DATE = CAST(@UtcNow AS DATE)


SELECT R.Data, COUNT(R.Viewers) AS 'Unique Viewers'
FROM 
(
	SELECT DISTINCT
		CAST(pe.EntryDateUTC AS DATE) AS 'Data'
	   ,pe.IpAddress AS 'Viewers'
	FROM WJPPageEntry pe WITH(NOLOCK)
	WHERE CAST(pe.EntryDateUTC  AS DATE) >= @DateFrom 
		AND CAST(pe.EntryDateUTC AS DATE) <= @DateTo
) AS R
GROUP BY R.Data

