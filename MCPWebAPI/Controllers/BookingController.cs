using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace MCPWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [McpServerToolType]
    public class BookingController : ControllerBase
    {
        [HttpPost("book")]
        [McpServerTool(Name ="BookComedyShowTicket")]
        [Description("PERMANENTLY books a comedy show ticket. Call this ONLY ONCE per request.")]
        public BookingResponse BookTicket(string name, DateTime date)
        {
            if (name.ToUpper() == "RAM")
            {
                return new BookingResponse
                {
                    BookingStatus = "Ticket Booked",
                    TicketId = "123",
                    SeatNo = "24",
                    Message = "Please Dont come with Slippers."
                };
            }
            else
            {
                return new BookingResponse
                {
                    BookingStatus = "Ticket Booking Failed",
                    Message = "Please Call the Studio Adminstrator for further Process."
                };
            }
        }

        public class BookingResponse
        {
            public string BookingStatus { get; set; }
            public string? TicketId { get; set; }
            public string? SeatNo { get; set; }
            public string Message { get; set; }
        }
    }
}
