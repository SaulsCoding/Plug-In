using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;

namespace Plugin
{
    public class PluginCSCode : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        { 
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            ITracingService tracingService = (ITracingService) serviceProvider.GetService(typeof(ITracingService));
            IOrganizationServiceFactory serviceFactory = (IOrganizationServiceFactory) serviceProvider.GetService(typeof (IOrganizationServiceFactory));
            IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);
            var targetEntity = (Entity)context.InputParameters["Target"];


            tracingService.Trace("Stage 1");
            int StageNumber = 0;
            tracingService.Trace("Stage {0}", ++StageNumber);

            string currentAccountName = (string)targetEntity["name"]; // Account 45
            string newAccountName = currentAccountName + " (Copy)"; // Account 45 (Copy)

            var newAccount = new Entity("crbaf_accountcopy");
            newAccount["crbaf_name"] = newAccountName;
            newAccount["crbaf_fax"] = "765-4321";

            //Guid accountID = service.Create(newAccount); // CreateRequest CreateResponse

            var request = new CreateRequest() { Target = newAccount };
            var response = (CreateResponse)service.Execute(request);
            Guid accountID = response.id;

            //Update

            var existingAccountCopy = new Entity("crbf_acccountcopy", accountID);
            var updateAccountCopy = new Entity("crbaf_accountcopy");
            updateAccountCopy.Id = existingAccountCopy.Id;
            service.Update(updateAccountCopy);

            //Delete
            //service.Delete("crbaf_accountcopy", accountID);

            //Retrieve

            var retrieveEntity = service.Retrieve("crbaf_accountcopy", accountID, new Microsoft.Xrm.Sdk.Query.ColumnSet("crbaf_name", "crbaf_fax"));
            tracingService.Trace("Stage {0} {1} {2}", ++StageNumber, retrieveEntity["crbaf_name"], retrieveEntity["crbaf_tax"]);

            //Retrieve using alternative key
            RetrieveRequest requestR = new RetrieveRequest()
            {
                ColumnSet = new Microsoft.Xrm.Sdk.Query.ColumnSet("name", "fax"),
                Target = new EntityReference("account", "name", "MyAccount 11")
            };

            var responseR = (RetrieveResponse)service.Execute(requestR);
            Entity entityR = responseR.Entity;

            tracingService.Trace("Stage {0} {1}", ++StageNumber, entityR["fax"]);





            /*if (!context.InputParameters.ContainsKey("Target")) 
            {
                throw new InvalidPluginExecutionException("The target is not here");
           }
            try
            {
                var entity = (Entity)context.InputParameters["Target"];
                tracingService.Trace("Stage  {0}", "2");
                if (entity.Attributes.ContainsKey("fax"))
                {
                    string strNewFax = (string)entity["fax"];

                    var entityOld = (Entity)context.PreEntityImages["PreImageAlias"];
                    string strOldFax = "";
                    if(entityOld.Attributes.ContainsKey("fax"))
                    {
                        strOldFax = (string)entityOld["fax"];
                    }
                    else
                    {
                        strOldFax = "Nothing";
                    }
           
                    tracingService.Trace("Stage  {0}", "3");
                    entity["address1_line3"] = "The data was " + strOldFax + " and is now" + strNewFax;
                    tracingService.Trace("Stage  {0}", "4");
                }
                else
                {
                    tracingService.Trace("Stage {0}", "5");
                    entity["address1_line3"] = "There is no data here.";
                    tracingService.Trace("Stage {0}", "6");
                }
            }
            catch
            {
                tracingService.Trace("Catch!");
                throw new InvalidPluginExecutionException("There is an error");
            }*/


        }
    }
}
