using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using Newtonsoft.Json;

namespace TicketContt.Controllers
{
    public class TController : ApiController
    {
        [Route("api/Student/StudentInfo")]
        [HttpGet]
        public HttpResponseMessage StudentInfo()
        {

            DataTable dts = new DataTable();
            dts.Columns.Add("StatusCode", typeof(string));
            dts.Columns.Add("Message", typeof(string));

            DataTable dtuserinfo = new DataTable();
            string result = "";

            ePresentConvertData.ePresentConvertData ObjJsonConvertData = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.Created);
            response.Content = new StringContent(result, Encoding.UTF8, "application/json");

            try
            {
                SqlConnection objcon = new SqlConnection(ConfigurationManager.AppSettings["mConnection"].ToString());
                SqlCommand Objcmd = new SqlCommand("SP_Student", objcon);
                Objcmd.CommandType = CommandType.StoredProcedure;
                Objcmd.Parameters.AddWithValue("@Mod_id", 1);
                objcon.Open();
                dtuserinfo.Load(Objcmd.ExecuteReader());
                objcon.Close();


                if (dtuserinfo.Rows.Count > 0)
                {
                    result = ObjJsonConvertData.DataTableToJSONWithJSONNet(dtuserinfo);
                    response.Content = new StringContent(result, Encoding.UTF8, "application/json");
                    return response;
                }
                else
                {
                    dts.Rows.Add(new Object[] { "103", "Failed-No Data Found" });
                    dts.AcceptChanges();
                    result = ObjJsonConvertData.DataTableToJSONWithJSONNet(dts);
                    response = Request.CreateResponse(HttpStatusCode.Created);
                    response.Content = new StringContent(result, Encoding.UTF8, "application/json");
                    return response;

                }

            }
            catch (Exception ex)
            {

                string message = ex.ToString();

                //objlogin.LogFileWrite(message.ToString());
                //objlogin.CreateErrorMessage(ex);
                //response.Content = new StringContent("{\"Status\": \" Error \"}", Encoding.UTF8, "application/json");
            }


            return response;


        }


    }
}
