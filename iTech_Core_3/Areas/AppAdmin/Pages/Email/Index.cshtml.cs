using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Mvc.RazorPages;
using iTech.Data;
using iTech.Helpers.Mail.Gmail;
using Microsoft.AspNetCore.Mvc;

namespace iTech.Areas.AppAdmin.Pages.Email
{
    public class IndexModel : PageModel
    {
        private readonly iTech.Data.ApplicationDbContext _context;

        private GmailHelper gmailHelper;

        [BindProperty(SupportsGet = true)]
        public int Days { get; set; } = 3;

        [BindProperty(SupportsGet = true)]
        public bool Preview { get; set; } = true;

        private bool Doit = true;

        public int CountInbox = 0;

        public int CountSent = 0;

        public List<GmailMessage> SkippedAlreadyExisted = new List<GmailMessage>();

        public List<GmailMessage> NewTickets = new List<GmailMessage>();

        public List<GmailMessage> NewMessages = new List<GmailMessage>();

        public List<GmailMessage> SkippedNotClient = new List<GmailMessage>();

        public List<GmailMessage> SkippedError = new List<GmailMessage>();

        public IndexModel(iTech.Data.ApplicationDbContext context)
        {
            _context = context;
            gmailHelper = new GmailHelper(context);
        }

        public IActionResult OnGet()
        {

            //DoIt();

            return Page();
        }


        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            DoIt();

            return Page();
        }

        public void DoIt()
        {
            gmailHelper.CreateTicket = !Preview;
            gmailHelper.DaysToCheck = DateTime.Now.AddDays(-(Days));

            if (Doit)
            {
                CountInbox = gmailHelper.ReadMailBox(GmailFolderTypes.Inbox);
                CountSent = gmailHelper.ReadMailBox(GmailFolderTypes.Sent);

                SkippedNotClient = gmailHelper.SkippedNotClient;
                SkippedAlreadyExisted = gmailHelper.SkippedAlreadyExisted;
                SkippedError = gmailHelper.SkippedError;
                NewMessages = gmailHelper.NewMessages;
                NewTickets = gmailHelper.NewTickets;

            }
        }


    }


}


