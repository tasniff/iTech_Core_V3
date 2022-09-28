using System;

namespace UbiDog.Helpers.Paging
{
    public class Pager
    {

        public int Page { get; set; } = 1;
        public int Count { get; set; } = 0;
        public int PageSize { get; set; } = 10;

        public string PagePath { get; set; } 

        public string PageQueryString { get; set; }



        public int TotalPages => (int)Math.Ceiling(decimal.Divide(Count, PageSize));
    }
}
