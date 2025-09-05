using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Xml.Linq;

namespace SecurityService.Controllers
{
    public class SecurityController : ApiController
    {
        [HttpGet]
        public string Verify(string user, string pass)
        {
            string filePath = HttpContext.Current.Server.MapPath("~/App_Data/Credentials.xml");
            XDocument doc = XDocument.Load(filePath);
            foreach (var userNode in doc.Descendants("User"))
            {
                if (userNode.Element("Username")?.Value == user && userNode.Element("Password")?.Value == pass)
                    return userNode.Element("Role")?.Value;
            }
            return "Invalid username or password";
        } 
    }
}