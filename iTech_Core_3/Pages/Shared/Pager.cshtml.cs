using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using JW;
using Microsoft.AspNetCore.Http;

namespace iTech.Pages.Shared
{
    public class PagerModel : PageModel
    {
        public PagerModel(Pager _pager)
        {
            //PagePath = HttpContext.Request.Path + HttpContext.Request.QueryString;

            Pager = _pager;


        }

        [BindProperty]
        public Pager Pager { get; set; }

        [BindProperty]
        public string PagePath { get; set; }

        [BindProperty]
        public string PageQueryString { get; set; }

        [BindProperty]
        public int TotalItems { get; set; } = 100;

        [BindProperty]
        public int CurrentPage { get; set; } = 1;

        [BindProperty]
        public int PageSize { get; set; } = 15;

        [BindProperty]
        public int MaxPages { get; set; } = 10;


        public void OnGet()
        {
            GetDefaults();

            Pager = new Pager(Pager.TotalItems, Pager.CurrentPage, PageSize, 15);


        }

        public void GetDefaults()
        {
            TotalItems = Pager.TotalItems;
            CurrentPage = Pager.CurrentPage;



            int totalPages = TotalItems / PageSize;
            //if (MaxPages > totalPages) MaxPages = totalPages;
            if (String.IsNullOrEmpty(PageQueryString)) PageQueryString = "?";

            if (PagePath.Contains("?"))
            {
                PagePath = PagePath + "&rPage=";
            }
            else
            {
                PagePath = PagePath + "?rPage=";
            }
            //Pager = (Pager)ViewData["Pager"];
            //PagePath = HttpContext.Request.Path;

            //if (HttpContext.Session.GetInt32("PagerPageSize") > 0)
            //{
            //    PageSize = Convert.ToInt32(HttpContext.Session.GetInt32("PagerPageSize"));
            //}
            //else
            //{
            //    PageSize = 15;
            //    HttpContext.Session.SetInt32("PagerPageSize", PageSize);
            //}

            //if (HttpContext.Session.GetInt32("PagerMaxPages") > 0)
            //{
            //    MaxPages = Convert.ToInt32(HttpContext.Session.GetInt32("PagerMaxPages"));
            //}
            //else
            //{
            //    MaxPages = 10;
            //    HttpContext.Session.SetInt32("PagerMaxPages", MaxPages);
            //}

        }
    }
}
