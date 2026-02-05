    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Web.Http;

    namespace TicketContt.Controllers
    {
        public class LoginController : ApiController
        {
            [Route("api/Login/AllUsr")]
            [HttpGet]
            public HttpResponseMessage AllUsr()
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
                    SqlCommand Objcmd = new SqlCommand("sp_userlogin", objcon);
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

              
                }


                return response;


            }
            [Route("api/Login/CondtionalUser")]
            [HttpGet]
            public HttpResponseMessage CondtionalUser(string username,string password)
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
                    SqlCommand Objcmd = new SqlCommand("sp_userlogin", objcon);
                    Objcmd.CommandType = CommandType.StoredProcedure;
                    Objcmd.Parameters.AddWithValue("@Mod_id", 2);
                    Objcmd.Parameters.AddWithValue("@Username", username);
                    Objcmd.Parameters.AddWithValue("@PasswordHash", password);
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


                }


                return response;

            }
        }
    }
