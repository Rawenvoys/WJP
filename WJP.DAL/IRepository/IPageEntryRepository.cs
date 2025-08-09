using WJP.DAL.ADO;

namespace WJP.DAL.IRepository
{
    public interface IPageEntryRepository
    {
        void Save(WJPPageEntryDto pageEntryDto);
    }
}
