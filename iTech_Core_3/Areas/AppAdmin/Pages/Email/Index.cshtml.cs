using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Mvc.RazorPages;
using iTech.Data;
using iTech.Helpers.Mail.Gmail;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace iTech.Areas.AppAdmin.Pages.Email
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        private GmailHelper gmailHelper;

        [BindProperty(SupportsGet = true)]
        public int Days { get; set; } = 3;

        [BindProperty(SupportsGet = true)]
        public bool Preview { get; set; } = false;

        [BindProperty(SupportsGet = true)]
        [Display(Name = "Domain")]
        public string DomainName { get; set; }

        //private bool Doit = true;

        //public int CountInbox = 0;

        //public int CountSent = 0;

        //public List<GmailMessage> SkippedAlreadyExisted = new List<GmailMessage>();

        //public List<GmailMessage> NewTickets = new List<GmailMessage>();

        //public List<GmailMessage> NewMessages = new List<GmailMessage>();

        //public List<GmailMessage> SkippedNotClient = new List<GmailMessage>();

        //public List<GmailMessage> SkippedError = new List<GmailMessage>();

        public List<GmailMessage> ProcessList = new List<GmailMessage>();

        public int InboxCount = 0;
        public int SentCount = 0;
        public int NewTicketCount = 0;
        public int NewMessageCount = 0;
        public int SkippedCount = 0;

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
            gmailHelper = new GmailHelper(context);
        }

        public IActionResult OnGet()
        {

            //DoIt();

            ViewData["ClientDomains"] = new ClientDomainRepo(_context).GetDomainsSelectList(null);

            return Page();
        }


        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            ViewData["ClientDomains"] = new ClientDomainRepo(_context).GetDomainsSelectList(null);

            DoIt();

            return Page();
        }

        public void DoIt()
        {
            gmailHelper.CreateTicket = !Preview;
            gmailHelper.DaysToCheck = DateTime.Now.AddDays(-(Days));

            if (DomainName != null) gmailHelper.DomainName = DomainName;


            gmailHelper.FullProcess();


            InboxCount = gmailHelper.InboxCount;
            SentCount = gmailHelper.SentCount;

            NewTicketCount = gmailHelper.NewTicketCount;
            NewMessageCount = gmailHelper.NewMessageCount;
            SkippedCount = gmailHelper.SkippedCount;

            ProcessList = gmailHelper.ProcessList.OrderByDescending(l => l.Date).ToList();

            //ProcessList.AddRange(gmailHelper.ProcessFolder(GmailFolderTypes.Inbox));
            //ProcessList.AddRange(gmailHelper.ProcessFolder(GmailFolderTypes.Sent));


            //CountInbox = gmailHelper.ReadMailBox(GmailFolderTypes.Inbox);
            //CountSent = gmailHelper.ReadMailBox(GmailFolderTypes.Sent);

            //SkippedNotClient = gmailHelper.SkippedNotClient;
            //SkippedAlreadyExisted = gmailHelper.SkippedAlreadyExisted;
            //SkippedError = gmailHelper.SkippedError;
            //NewMessages = gmailHelper.NewMessages;
            //NewTickets = gmailHelper.NewTickets;

        }


    }


}


