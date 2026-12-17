using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.LiveData
{
    public interface ILiveDataService
    {
        Task<LiveDataServiceVM> GetLiveDataAsync();
    }
}
