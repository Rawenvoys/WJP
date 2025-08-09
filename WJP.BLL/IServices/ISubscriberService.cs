using WJP.Common.ViewModels;

namespace WJP.BLL.IServices
{
    public interface ISubscriberService
    {
        SaveSubscriberResultViewModel SaveSubscriber(SaveSubscriberViewModel vm);
    }
}
