--------------------------------------------------------------------------------------------
-- Create store procedure: <procedure_name, sysname, PV_WJPProcName>
--------------------------------------------------------------------------------------------
if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[<procedure_name, sysname, PV_WJPProcName>]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)
drop procedure [dbo].[<procedure_name, sysname, PV_WJPProcName>]
GO
print 'Create procedure <procedure_name, sysname, PV_WJPProcName>';
GO
CREATE PROCEDURE [dbo].[<procedure_name, sysname, PV_WJPProcName>]
(
	----------------------------
	--add parameters here !!!!!!
	----------------------------
)
AS
BEGIN
	
	SET NOCOUNT ON;
	
	--------------------------------------
	--add store procedure body here !!!!!!
	--------------------------------------

	IF @@ERROR<>0 GOTO ExecutingError;
	
	--------------------------------------------------------------------------
	-- end of store procedure
	RETURN(0);

	ExecutingError:
	RETURN(99);
END;
GO
--- End Of <procedure_name, sysname, PV_WJPProcName>
