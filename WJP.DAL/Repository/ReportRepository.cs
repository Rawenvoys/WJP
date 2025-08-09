using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using WJP.DAL.IRepository;
using WJP.DAL.Queries;
using WJP.DAL.SpParams;
using WJP.DAL.SpResult.Report;

namespace WJP.DAL.Repository
{
    public class ReportRepository : BaseRepository, IReportRepository
    {
        public List<P_WJPGetPageEntryReportDto> GetPageEntryReport(P_WJPGetPageEntryReportParams parameters)
        {
            try
            {
                return db.Query<P_WJPGetPageEntryReportDto>(ReportQuery.P_WJPGetPageEntryReport, parameters, commandType: CommandType.StoredProcedure).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
