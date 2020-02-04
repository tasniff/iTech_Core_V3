using System;
using iTech.Data;
using MimeKit;
using System.Net.Mail;
using Google.Apis.Util;
using System.Collections.Generic;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using System.Threading;
//using iTech.Helpers.Email;

namespace Console_Email
{
    class Program
    {

        static  ApplicationDbContext _context;
        //static GmailHelper gmailHelper;



        public Program(ApplicationDbContext context)
        {
            _context = context;
            //gmailHelper = new GmailHelper(context);

        }

        static List<GmailMessage> InBoxMessages { get; set; } = new List<GmailMessage>();
        static List<GmailMessage> SentMessages { get; set; } = new List<GmailMessage>();


        static void Main(string[] args)
        {
            RunMain();
            Console.WriteLine("Works!");
            Console.WriteLine(InBoxMessages.Count);

            Console.WriteLine(SentMessages.Count);

        }

        static async Task<bool> RunMain()
        {

            //InBoxMessages = await gmailHelper.ReadInBox();

            //SentMessages = await gmailHelper.ReadSent();

            return true;

        }


    }




}



