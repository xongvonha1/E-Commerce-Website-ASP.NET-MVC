using ECommerceMVC.Data;
using ECommerceMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Options;

namespace ECommerceMVC.ViewComponents
{
    public class MenuLoaiViewComponent: ViewComponent
    {
        private readonly Hshop2023Context _dapper;

        public MenuLoaiViewComponent(Hshop2023Context dapper)
        {
            _dapper = dapper;
        }

        public IViewComponentResult Invoke(string viewType = "Default")
        {
            var data = _dapper.Loais.Select(options => new MenuLoaiVM
            {
                MaLoai = options.MaLoai,
                TenLoai = options.TenLoai,
                Soluong = options.HangHoas.Count
            }).OrderBy(option => option.TenLoai);

            return View(viewType,data); // Default.cshtml
        }
    }
}