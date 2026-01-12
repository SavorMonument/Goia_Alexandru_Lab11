using Goia_Alexandru_Lab11_Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Goia_Alexandru_Lab11_Maui.Data
{
    public interface IRestService
    {
        Task<List<ShopList>> RefreshDataAsync();

        Task SaveShopListAsync(ShopList item, bool isNewItem);

        Task DeleteShopListAsync(int id);
    }
}
