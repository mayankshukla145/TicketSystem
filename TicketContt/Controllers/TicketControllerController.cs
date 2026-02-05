using Newtonsoft.Json;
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
    public class TicketControllerController : ApiController
    {

        [Route("api/Ticket/Create")]
        [HttpPost]
        public HttpResponseMessage CreateTicket([FromBody] TicketCreateModel model)
        {
            DataTable dt = new DataTable();
            DataTable dts = new DataTable();
            dts.Columns.Add("StatusCode");
            dts.Columns.Add("Message");

            string result = "";
            var response = Request.CreateResponse(HttpStatusCode.OK);
            ePresentConvertData.ePresentConvertData json =
                new ePresentConvertData.ePresentConvertData();

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_CreateTicket", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Subject", model.Subject);
                    cmd.Parameters.AddWithValue("@Description", model.Description);
                    cmd.Parameters.AddWithValue("@Priority", model.Priority);
                    cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);

                    con.Open();
                    dt.Load(cmd.ExecuteReader());
                }

                if (dt.Rows.Count > 0)
                    result = json.DataTableToJSONWithJSONNet(dt);
                else
                {
                    dts.Rows.Add("103", "Ticket Not Created");
                    result = json.DataTableToJSONWithJSONNet(dts);
                }
            }
            catch (Exception ex)
            {
                dts.Rows.Add("500", ex.Message);
                result = json.DataTableToJSONWithJSONNet(dts);
            }

            response.Content = new StringContent(result, Encoding.UTF8, "application/json");
            return response;
        }

        public class TicketCreateModel
        {
            public string Subject { get; set; }
            public string Description { get; set; }
            public string Priority { get; set; }
            public int CreatedBy { get; set; }
        }


        
        [Route("api/Ticket/TicketList")]
        [HttpGet]
        public HttpResponseMessage TicketList(int userId, string role)
        {
            DataTable dt = new DataTable();
            string result = "";

            var json = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                using (SqlConnection con =
                    new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_GetTicketList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Role", role);

                    con.Open();
                    dt.Load(cmd.ExecuteReader());
                }

                result = json.DataTableToJSONWithJSONNet(dt);
            }
            catch (Exception ex)
            {
                dt.Columns.Add("StatusCode");
                dt.Columns.Add("Message");
                dt.Rows.Add("500", ex.Message);
                result = json.DataTableToJSONWithJSONNet(dt);
            }

            response.Content =
                new StringContent(result, Encoding.UTF8, "application/json");
            return response;
        }
        [Route("api/Ticket/UpdateStatus")]
        [HttpPost]
        public HttpResponseMessage UpdateStatus(int TicketId, string NewStatus, string UpdatedBy)
        {
            DataTable dt = new DataTable();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateTicketStatus", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TicketId", TicketId);
                cmd.Parameters.AddWithValue("@NewStatus", NewStatus);
                cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy);

                con.Open();
                dt.Load(cmd.ExecuteReader());
            }

            response.Content =
                new StringContent(JsonConvert.SerializeObject(dt),
                Encoding.UTF8, "application/json");

            return response;
        }
        [Route("api/Ticket/GetAssignableUsers")]
        [HttpGet]
        public HttpResponseMessage GetAssignableUsers()
        {
            DataTable dt = new DataTable();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd = new SqlCommand("sp_GetAssignableUsers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }

            response.Content =
                new StringContent(JsonConvert.SerializeObject(dt),
                Encoding.UTF8, "application/json");

            return response;
        }

        [Route("api/Ticket/AssignTicket")]
        [HttpPost]
        public HttpResponseMessage AssignTicket(int TicketId, string AssignedTo, string UpdatedBy)
        {
            DataTable dt = new DataTable();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd = new SqlCommand("sp_AssignTicket", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TicketId", TicketId);
                cmd.Parameters.AddWithValue("@AssignedTo", AssignedTo);
                cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy);

                con.Open();
                dt.Load(cmd.ExecuteReader());
            }

            response.Content =
                new StringContent(JsonConvert.SerializeObject(dt),
                Encoding.UTF8, "application/json");

            return response;
        }
        [Route("api/Ticket/AddComment")]
        [HttpPost]
        public HttpResponseMessage AddComment(int TicketId, string Comment, string CreatedBy)
        {
            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd = new SqlCommand("sp_AddTicketComment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TicketId", TicketId);
                cmd.Parameters.AddWithValue("@Comment", Comment);
                cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Request.CreateResponse(HttpStatusCode.OK, "Comment Added");
        }


        [Route("api/Ticket/GetTicketHistory")]
        [HttpGet]
        public HttpResponseMessage GetTicketHistory(int TicketId)
        {
            DataTable dt = new DataTable();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd = new SqlCommand("sp_GetTicketHistory", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TicketId", TicketId);

                con.Open();
                dt.Load(cmd.ExecuteReader());
            }

            string json =
                JsonConvert.SerializeObject(dt);

            response.Content =
                new StringContent(json, Encoding.UTF8, "application/json");

            return response;
        }


        [Route("api/Ticket/TicketDetails")]
        [HttpGet]
        public HttpResponseMessage TicketDetails(int ticketId)
        {
            DataTable dt = new DataTable();
            string result = "";

            ePresentConvertData.ePresentConvertData json = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_GetTicketDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TicketId", ticketId);

                    con.Open();
                    dt.Load(cmd.ExecuteReader());
                }

                result = json.DataTableToJSONWithJSONNet(dt);
            }
            catch (Exception ex)
            {
                dt.Columns.Add("StatusCode");
                dt.Columns.Add("Message");
                dt.Rows.Add("500", ex.Message);
                result = json.DataTableToJSONWithJSONNet(dt);
            }

            response.Content = new StringContent(result, Encoding.UTF8, "application/json");
            return response;
        }
    }
}
 