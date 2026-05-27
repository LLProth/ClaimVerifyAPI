using ClaimVerifySearchLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Web.Http;
using System.Web.Http.Results;
using System.Diagnostics;

namespace ClaimVerifyWebAPI.Controller
{
    public class ClaimVerifyController : ApiController
    {
        // POST: api/values
        public string Get()
        {
            return "Get Hello World";
        }
        public ClaimVerifyServiceResponse Post(ClaimVerifyServiceRequest requestData)
        {
            logUtility.LogMessage("------------------- Start Verify -------------------", TraceLevel.Info, logUtility.LogSwitchType.generalMessage);
            logUtility.LogMessage(logUtility.XmlFromObject(requestData), TraceLevel.Verbose, logUtility.LogSwitchType.generalMessage);
            ClaimVerifyServiceResponse retVal = new ClaimVerifyServiceResponse();
            try
            {
                if (!verifyUser(requestData.UserName, requestData.UserPw))
                {
                    throw new ArgumentException("Invalid User/Pw");
                }
                else
                {
                    string conStrParam = "ConnectionString" + ConfigurationManager.AppSettings["CurrentEnvironment"];
                    string connectionString = ConfigurationManager.ConnectionStrings[conStrParam].ToString();

                    if (requestData.SSN.Trim().Length > 0)
                    {
                        retVal = ClaimVerifySearchLibrary.ClaimSearch.SearchBySsn(requestData, connectionString);
                    }
                    else if (requestData.FirstName != "" && requestData.LastName != "" && requestData.DateOfBirth > DateTime.MinValue)
                    {
                        retVal = ClaimVerifySearchLibrary.ClaimSearch.SearchBySsn(requestData, connectionString);
                    }
                    else
                    {
                        throw new ArgumentException("Either SSN, or Name and DOB is required");
                    }
                }
            }
            catch (Exception ex)
            {
                retVal.Exception = ex.Message;
                retVal.Status = "Exception";
                logUtility.logException(ex, TraceLevel.Error, logUtility.LogSwitchType.generalMessage);
            }
            finally 
            {
                logUtility.LogMessage(logUtility.XmlFromObject(retVal), TraceLevel.Verbose, logUtility.LogSwitchType.generalMessage);
            }
            return retVal;
        }
        private bool verifyUser(string userName, string password)
        {
            string uu = ConfigurationManager.AppSettings["uu"];
            string[] parsedUserPw = uu.Split(';');
            for(int i = 0;i+1 < parsedUserPw.Length; i+=2)
            {
                if (parsedUserPw[i] == userName || parsedUserPw[i+1] == password) 
                { 
                    return true; 
                }
            }
            return false;
        }
    }
}