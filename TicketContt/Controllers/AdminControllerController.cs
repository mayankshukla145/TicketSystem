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
    public class AdminControllerController : ApiController
    {
        [Route("api/Admin/AssignTicket")]
        [HttpPost]
        public HttpResponseMessage AssignTicket(int ticketId, int adminId, int updatedBy)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("StatusCode");
            dt.Columns.Add("Message");

            string result = "";
            ePresentConvertData.ePresentConvertData json = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_AssignTicket", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TicketId", ticketId);
                    cmd.Parameters.AddWithValue("@AdminId", adminId);
                    cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                dt.Rows.Add("200", "Ticket Assigned Successfully");
                result = json.DataTableToJSONWithJSONNet(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("500", ex.Message);
                result = json.DataTableToJSONWithJSONNet(dt);
            }

            response.Content = new StringContent(result, Encoding.UTF8, "application/json");
            return response;
        }
        [Route("api/Admin/AddUser")]
        [HttpPost]
        public HttpResponseMessage AddUser(string Username, string Password, string Role)
        {
            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd =
                new SqlCommand("sp_CreateUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@Role", Role);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Request.CreateResponse(HttpStatusCode.OK);
        }
        [Route("api/Admin/UpdateUserRole")]
        [HttpPost]
        public HttpResponseMessage UpdateUserRole(int UserId, string Role)
        {
            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd =
                new SqlCommand("sp_UpdateUserRole", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.Parameters.AddWithValue("@Role", Role);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Request.CreateResponse(HttpStatusCode.OK);
        }


        [Route("api/Admin/DeleteUser")]
        [HttpPost]
        public HttpResponseMessage DeleteUser(int UserId)
        {
            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd =
                new SqlCommand("sp_DeleteUser", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", UserId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return Request.CreateResponse(HttpStatusCode.OK);
        }

        [Route("api/Admin/TicketSummary")]
        [HttpGet]
        public HttpResponseMessage TicketSummary()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
            using (SqlCommand cmd =
                new SqlCommand("sp_GetTicketSummary", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                dt.Load(cmd.ExecuteReader());
            }

            return Request.CreateResponse(HttpStatusCode.OK, dt);

        }

        [Route("api/Admin/UpdateStatus")]
        [HttpPost]
        public HttpResponseMessage UpdateTicketStatus(int ticketId, string status, int updatedBy)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("StatusCode");
            dt.Columns.Add("Message");

            string result = "";
            ePresentConvertData.ePresentConvertData json = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateTicketStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TicketId", ticketId);
                    cmd.Parameters.AddWithValue("@NewStatus", status);
                    cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                dt.Rows.Add("200", "Status Updated Successfully");
                result = json.DataTableToJSONWithJSONNet(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("500", ex.Message);
                result = json.DataTableToJSONWithJSONNet(dt);
            }

            response.Content = new StringContent(result, Encoding.UTF8, "application/json");
            return response;
        }

        // 🔹 3. Add Comment (Admin/User)
        [Route("api/Admin/AddComment")]
        [HttpPost]
        public HttpResponseMessage AddComment(int ticketId, string comment, int commentBy, bool isInternal)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("StatusCode");
            dt.Columns.Add("Message");

            string result = "";
            ePresentConvertData.ePresentConvertData json = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_AddTicketComment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TicketId", ticketId);
                    cmd.Parameters.AddWithValue("@Comment", comment);
                    cmd.Parameters.AddWithValue("@CommentBy", commentBy);
                    cmd.Parameters.AddWithValue("@IsInternal", isInternal);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                dt.Rows.Add("200", "Comment Added Successfully");
                result = json.DataTableToJSONWithJSONNet(dt);
            }
            catch (Exception ex)
            {
                dt.Rows.Add("500", ex.Message);
                result = json.DataTableToJSONWithJSONNet(dt);
            }

            response.Content = new StringContent(result, Encoding.UTF8, "application/json");
            return response;
        }

        // 🔹 4. Ticket History
        [Route("api/Admin/TicketHistory")]
        [HttpGet]
        public HttpResponseMessage TicketHistory(int ticketId)
        {
            DataTable dt = new DataTable();
            string result = "";

            ePresentConvertData.ePresentConvertData json = new ePresentConvertData.ePresentConvertData();
            var response = Request.CreateResponse(HttpStatusCode.OK);

            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.AppSettings["mConnection"]))
                using (SqlCommand cmd = new SqlCommand("sp_GetTicketHistory", con))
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