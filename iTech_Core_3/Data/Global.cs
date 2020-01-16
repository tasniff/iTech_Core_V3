using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
//using System.Threading;
using Google.Apis.Auth;
using Google.Apis.Util.Store;
using System.Threading;
using Microsoft.EntityFrameworkCore;

namespace iTech.Data
{
    public class Global
    {
        private static IHttpContextAccessor _httpContextAccessor;
        private static ITempDataDictionaryFactory _tempDataDictionaryFactory;

        private readonly ApplicationDbContext context;

        public Global(ApplicationDbContext db)
        {
            context = db;
        }
        public static void Configure(IHttpContextAccessor httpContextAccessor, ITempDataDictionaryFactory tempDataDictionaryFactory)
        {
            _httpContextAccessor = httpContextAccessor;
            _tempDataDictionaryFactory = tempDataDictionaryFactory;
        }

        public static string GetUserId()
        {
            return _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        public static bool IsAuthenticated()
        {
            return _httpContextAccessor.HttpContext.User.Identity.IsAuthenticated;
        }

        public SelectList GetClientTicketStatusesSelectListByClientid(int clientid)
        {
            IEnumerable<ClientTicketStatus> statuses = new List<ClientTicketStatus>();

            statuses = context.ClientTicketStatuses
                .Where(c => c.ClientId == clientid)
                .Where(c => c.Disabled == false)
                .OrderBy(c => c.Order)
                .ToList();

            return new SelectList(statuses, "ClientTicketStatusId", "Name");
        }
        public SelectList GetCompanySelectListByCompanyId(int companyid)
        {
            IEnumerable<Company> companies = new List<Company>();

            companies = context.Companies
                .Where(c => c.CompanyId == companyid)
                .ToList();

            return new SelectList(companies, "CompanyId", "Name");
        }

        public SelectList GetAllCompaniesSelectList()
        {
            IEnumerable<Company> companies = new List<Company>();

            companies = context.Companies
                .Where(c => c.Disabled == false)
                .ToList();

            return new SelectList(companies, "CompanyId", "Name");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        public SelectList GetClientSelectListByClientId(int clientid)
        {
            IEnumerable<Client> clients = new List<Client>();

            clients = context.Clients
                .Where(c => c.ClientId == clientid)
                .ToList();

            return new SelectList(clients, "ClientId", "Name");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyid"></param>
        /// <param name="clientid"></param>
        /// <returns></returns>
        public SelectList GetClientSelectListByCompanyId(int companyid, int? clientid)
        {
            IEnumerable<Client> clients = new List<Client>();

            clients = context.Clients
                .Where(c => c.CompanyId == companyid)
                .Where(c => c.Company.Disabled == false)
                .Where(c => c.Disabled == false)
                .ToList();

            return new SelectList(clients, "ClientId", "Name", clientid);
        }

        /// <summary>
        /// Gets not already assigned company rates
        /// </summary>
        /// <param name="companyid"></param>
        /// <param name="clientId"></param>
        /// <param name="companyrateid"></param>
        /// <returns></returns>
        public SelectList GetCompanyRatesNotAssignedToClient(int companyid, int clientId)
        {
            List<int> existing = new List<int>();
            existing = context.ClientRates
                .Where(c => c.ClientId == clientId)
                .Select(c => c.CompanyRateId)
                .ToList();

            IEnumerable<CompanyRate> rates = new List<CompanyRate>();

            rates = context.CompanyRate
                .Where(c => c.CompanyId == companyid)
                .Where(c => c.Company.Disabled == false)
                .Where(c => c.Disabled == false)
                .Where(c => !existing.Contains(c.CompanyRateId))
                .OrderBy(c => c.Name)
                .ToList();

            return new SelectList(rates, "CompanyRateId", "Name");
        }

        public SelectList GetCompanyRatesSelectListByCompanyRateId(int companyRateId)
        {
            IEnumerable<CompanyRate> rates = new List<CompanyRate>();
            rates = context.CompanyRate
                .Where(c => c.CompanyRateId == companyRateId)
                .ToList();
            return new SelectList(rates, "CompanyRateId", "Name", companyRateId);
        }

        public SelectList GetCompanyRatesSelectListByCompanyId(int companyid, int? companyRateId)
        {
            IEnumerable<CompanyRate> rates = new List<CompanyRate>();
            rates = context.CompanyRate
                .Where(c => c.CompanyId == companyid)
                .Where(c => c.Company.Disabled == false)
                .Where(c => c.Disabled == false)
                .Where(c => c.StartDate != null)
                .Where(c => c.StartDate.Value.Date <= DateTime.Today)
                .Where(c => c.EndDate.Value == null || c.EndDate.Value > DateTime.Today)
                .OrderBy(c => c.Name)
                .ToList();
            return new SelectList(rates, "CompanyRateId", "Name", companyRateId);
        }

        public SelectList GetClientRatesSelectListByClientId(int clientid)
        {
            IEnumerable<ClientRate> rates = new List<ClientRate>();
            rates = context.ClientRates
                .Where(c => c.ClientId == clientid)
                .Where(c => c.CompanyRate.Disabled == false)
                .Where(c => c.Disabled == false)
                .OrderBy(c => c.Order)
                .ToList();
            return new SelectList(rates, "ClientRateId", "Name");
        }

        public SelectList GetPrivacyTypes(int? privacytypeid)
        {
            IEnumerable<PrivacyType> types = new List<PrivacyType>();
            types = context.PrivacyTypes
                .Where(p => p.Disabled == false)
                .ToList();
            return new SelectList(types, "PrivacyTypeId", "Name", privacytypeid);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <param name="message"></param>
        /// <param name="reason"></param>
        public static void Display_Message(int result, string message, int? reason = LogCode.Success)
        {
            var tempData = _tempDataDictionaryFactory.GetTempData(_httpContextAccessor.HttpContext);

            switch (result)
            {
                case 3:
                    tempData["Result-Message-Heading"] = "Error";
                    tempData["Result-Message-Class"] = "result-message alert alert-danger alert-dismissible";
                    tempData["Result-Message-Icon"] = "fa-exclamation-circle";
                    break;
                case 2:
                    tempData["Result-Message-Heading"] = "Warning";
                    tempData["Result-Message-Class"] = "result-message alert alert-warning alert-dismissible";
                    tempData["Result-Message-Icon"] = "fa-exclamation-triangle";
                    break;
                default:
                    tempData["Result-Message-Heading"] = "Success";
                    tempData["Result-Message-Class"] = "result-message alert alert-success alert-dismissible";
                    tempData["Result-Message-Icon"] = "fa-check";
                    break;
            }
            tempData["Result-Message"] = message;
        }

        public static async Task<UserCredential> GetGoogleOauth2Credentials()
        {
            UserCredential credential;
            string[] scopes = new string[] { }; // user basic profile

            //Read client id and client secret from Web config file

            credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                new ClientSecrets
                {
                    ClientId = "9604236198-q7uchsgi68f0l82kvahsp9s51vetv4qs.apps.googleusercontent.com",
                    ClientSecret = "o0Z15Dc8ixXd5kDXXg2juzUg"
                },
                scopes,
                "user",
                CancellationToken.None,
                new FileDataStore("Auth.Api.Store")
            );
            return credential;




            //var jwtPayload = GoogleJsonWebSignature.ValidateAsync(credential.Token.IdToken).Result;
            //var username = jwtPayload.Email;
        }

        public int GetClientIdFromDomain(string domain)
        {
            int id = context.ClientDomains
                .Where(d => d.Domain.ToLower().Trim() == domain.ToLower().Trim())
                .Select(d => d.ClientId)
                .FirstOrDefault();
            return id;
        }

        public int TicketCreate(ClientTicket ticket)
        {
            context.ClientTickets.Add(ticket);
            context.SaveChanges();
            return ticket.ClientTicketId;
        }

        public int TicketNoteCreate(ClientTicketNote note)
        {
            context.ClientTicketNotes.Add(note);
            context.SaveChanges();
            return note.ClientTicketNoteId;
        }

        public int CheckReferences(List<string> references)
        {
            int ticketid = context.ClientTicketNotes
                .Include(n => n.ClientTicket)
                .Where(n => references.Contains(n.MessageId))
                .Select(n => n.ClientTicketId)
                .FirstOrDefault();

            return (ticketid);
        }

    }
}

namespace iTech.Helpers.RouteDataHelper
{
    public class MyRouteDataHelper
    {
        public static Dictionary<string, string> RouteData = new Dictionary<string, string>();
        public static List<string> RouteDataKeys = new List<string> {
            "rCompanyId",
            "rClientId",
            "rClientTicketId"
            };

        public MyRouteDataHelper()
        {
            RouteData.Clear();
        }
    }
}

namespace iTech.PageFilters.Filters
{
    using iTech.Helpers.RouteDataHelper;
    using Microsoft.AspNetCore.Mvc.RazorPages;

    public class GlobalAsyncPageFilter : IAsyncPageFilter
    {
        public GlobalAsyncPageFilter()
        {

        }

        public async Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            await Task.CompletedTask;
        }

        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            PageModel page = (PageModel)context.HandlerInstance;

            MyRouteDataHelper.RouteData.Clear();

            foreach (string key in MyRouteDataHelper.RouteDataKeys)
            {
                if (context.RouteData.Values.TryGetValue(key, out var outValue))
                {
                    string value = outValue.ToString();
                    if (!String.IsNullOrEmpty(value))
                    {
                        MyRouteDataHelper.RouteData.TryAdd(key, value);
                        page.ViewData[key] = outValue;
                    }
                }
            }



            //page.ViewData["rCompanyId2"] = context.RouteData.Values.Where(c => c.Key == "rCompanyId").FirstOrDefault().ToString();

            await next.Invoke();
        }
    }
}
struct LogCode
{
    public const int Success = 1;
    public const int PermissionDenied = 2;
    public const int Null = 3;
    public const int ObjectNull = 4;
    public const int ModelStateNotValid = 5;
    public const int Generic = 6;
    public const int Exists = 7;

}

struct DisplayMessageResult
{
    public const int Success = 1;
    public const int Warning = 2;
    public const int Error = 3;

}


struct EnabledOptions
{
    public const int Enabled = 1;
    public const int Disabled = 2;
    public const int All = 3;
}

public class DisplayMessages
{
    public const string ModelStateInvalid = "Invalid Model State";
    public const string RecordUpdated = "Record Updated";
    public const string RecordCreated = "Record Created";
    public const string RecordDeleted = "Record Deleted";
    public const string SettingsCleared = "Settings Cleared";
    public const string InvoiceGenerated = "Invoice Generated";
    public const string InvoiceWorkCleared = "Invoice Work Cleared";
    public const string Error = "Error";
}