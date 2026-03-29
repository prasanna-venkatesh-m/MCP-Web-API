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
        private static List<BookingResponse> bookingList = new List<BookingResponse>();

        // CREATE
        [HttpPost("book")]
        [McpServerTool(Name = "BookComedyShowTicket")]
        [Description("PERMANENTLY books a comedy show ticket. Call this ONLY ONCE per request.")]
        public BookingResponse BookTicket(string name, DateTime date)
        {
            var booking = new BookingResponse
            {
                BookingStatus = "Ticket Booked",
                TicketId = Guid.NewGuid().ToString(),
                SeatNo = new Random().Next(1, 100).ToString(),
                Message = "Booking Successful. Please Dont wear slippers and Dont carry Non-veg foods",
                Name = name,
                BookingDate = date,
            };

            bookingList.Add(booking);
            return booking;
        }

        // READ ALL
        [HttpGet]
        [McpServerTool(Name = "GetAllBookedTickets")]
        [Description("Retrieves ALL booked comedy show tickets.")]
        public List<BookingResponse> GetAllTickets()
        {
            return bookingList;
        }

        // READ BY ID
        [HttpGet("{ticketId}")]
        [McpServerTool(Name = "GetComedyShowTicketById")]
        [Description("Fetches a SINGLE comedy show ticket using the Ticket ID.")]
        public BookingResponse GetTicketById(string ticketId)
        {
            var ticket = bookingList.FirstOrDefault(x => x.TicketId == ticketId);

            if (ticket == null)
                throw new Exception("Ticket was not found or Ticket is invalid");

            return ticket;
        }

        // UPDATE
        [HttpPut("{ticketId}")]
        [McpServerTool(Name = "UpdateComedyShowTicket")]
        [Description("Updates an EXISTING comedy show ticket details like name and booking date.")]
        public BookingResponse UpdateTicket(string ticketId, string name, DateTime date)
        {
            var ticket = bookingList.FirstOrDefault(x => x.TicketId == ticketId);

            if (ticket == null)
                throw new Exception("Ticket was not found or Ticket is invalid");

            ticket.Name = name;
            ticket.BookingDate = date;
            ticket.Message = "Ticket Updated";

            return ticket;
        }

        // DELETE
        [HttpDelete("{ticketId}")]
        [McpServerTool(Name = "CancelComedyShowTicket")]
        [Description("CANCELS a booked comedy show ticket permanently. This action cannot be undone.")]
        public string DeleteTicket(string ticketId)
        {
            var ticket = bookingList.FirstOrDefault(x => x.TicketId == ticketId);

            if (ticket == null)
                throw new Exception("Ticket was not found or Ticket is invalid");

            bookingList.Remove(ticket);
            return "Ticket was cancelled. Refund will be credited into your account within 18 hrs.";
        }

        public class BookingResponse
        {
            public string BookingStatus { get; set; }
            public string? TicketId { get; set; }
            public string? SeatNo { get; set; }
            public string Message { get; set; }
            public string Name { get; set; }
            public DateTime BookingDate { get; set; }
        }
    }
}