using System.Collections.Generic;
using WJP.DAL.SpParams;
using WJP.DAL.SpResult.Report;

namespace WJP.DAL.IRepository
{
    public interface IReportRepository
    {
        List<P_WJPGetPageEntryReportDto> GetPageEntryReport(P_WJPGetPageEntryReportParams parameters);
    }
}
