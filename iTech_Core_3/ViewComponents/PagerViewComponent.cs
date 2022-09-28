using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace iTech.ViewComponents
{
    public class PagerViewComponent : ViewComponent
    {
        private static IHttpContextAccessor _httpContextAccessor;
        private static ITempDataDictionaryFactory _tempDataDictionaryFactory;

        public PagerViewComponent()
        {
        }

        public static void Configure(IHttpContextAccessor httpContextAccessor, ITempDataDictionaryFactory tempDataDictionaryFactory)
        {
            _httpContextAccessor = httpContextAccessor;
            _tempDataDictionaryFactory = tempDataDictionaryFactory;
        }

        //public async Task<IViewComponentResult> InvokeAsync(PagerViewModel viewmodel)
        public IViewComponentResult Invoke(PagerViewModel viewmodel)
        {
            //viewmodel.PagePath = _httpContextAccessor.HttpContext.Request.Path + (_httpContextAccessor.HttpContext.Request.QueryString != null ? _httpContextAccessor.HttpContext.Request.QueryString.ToString() : "");

            viewmodel.CurrentPage = viewmodel.Pager.CurrentPage;
            viewmodel.TotalItems = viewmodel.Pager.TotalItems;
            viewmodel.TotalPages = viewmodel.Pager.TotalPages;
            viewmodel.PageSize = viewmodel.Pager.PageSize;

            int totalPages = viewmodel.TotalItems / viewmodel.PageSize;
            if (viewmodel.TotalPages > totalPages) viewmodel.TotalPages = totalPages + 1;

            if (!String.IsNullOrEmpty(viewmodel.PageQueryString))
            {
                var qs = HttpUtility.ParseQueryString(viewmodel.PageQueryString);
                qs.Remove("rPage");
                viewmodel.PageQueryString = qs.ToString();
            }

            viewmodel.PagePath = viewmodel.PagePath + "?" + viewmodel.PageQueryString;



            if (String.IsNullOrEmpty(viewmodel.PageQueryString))
            {
                viewmodel.PagePath = viewmodel.PagePath + "rPage=";
            }
            else
            {
                viewmodel.PagePath = viewmodel.PagePath + "&rPage=";
            }


            viewmodel.Pager = new JW.Pager(viewmodel.TotalItems, viewmodel.CurrentPage, viewmodel.PageSize, viewmodel.TotalPages);

            return View(viewmodel);
        }

    }


    public class PagerViewModel
    {
        public PagerViewModel()
        {
            //Pager = new JW.Pager(TotalItems, CurrentPage);
        }

        public JW.Pager Pager { get; set; }

        public string PagePath { get; set; }

        public string PageQueryString { get; set; }

        public int TotalItems { get; set; } = 100;

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 15;

        public int TotalPages { get; set; } = 10;

        public bool UseAjax { get; set; }

        public string DivId { get; set; }

        public int MaxPages { get; set; } = 20;
    }

}
