using ItAssetTracker.Api;
using ItAssetTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
namespace ItAssetTracker.Tests
{
    public class TicketsControllerTests
    {
        public TicketsControllerTests() {
        
        
        
        }
        ItAssetTrackerContext context;


        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        public async Task Setup(int testInt)
        {
            //Arrange
            SqliteConnection sqliteConnection = new SqliteConnection("Filename=:memory:");

            sqliteConnection.Open();

            var options = new DbContextOptionsBuilder<ItAssetTrackerContext>().UseSqlite(sqliteConnection).Options;

             context= new ItAssetTrackerContext(options);

            context.Database.EnsureCreated();


            var maria = new Employee
            {
                name = "Maria Lopez",
                email = "maria.lopez@example.com",
                department = "Accounting",
                role = Role.employee
            };

            var jordan = new Employee
            {
                name = "Jordan Reyes",
                email = "jordan.reyes@example.com",
                department = "IT",
                role = Role.technician
            };
            var laptop = new Asset
            {
                assetTag = "LT-0142",
                assetType = "Laptop",
                make = "Dell",
                model = "Latitude 5440",
                purchaseDate = new DateTime(2023, 3, 14),
                condition = AssetCondition.noIssue,
                assignedTo = maria
            };

            var monitor = new Asset
            {
                assetTag = "MN-0210",
                assetType = "Monitor",
                make = "Dell",
                model = "P2422H",
                purchaseDate = new DateTime(2024, 6, 3),
                condition = AssetCondition.noIssue
            };

            var openTicket = new Ticket
            {
                ticketNumber = "T-1047",
                ticketTitle = "Battery won't charge",
                ticketDescription = "Laptop shuts off as soon as it is unplugged.",
                ticketStatus = TicketStatus.open,
                createdDate = new DateTime(2026, 12, 10),
                linkedAsset = laptop,
                submittedBy = maria
            };

            var assignedTicket = new Ticket
            {
                ticketNumber = "T-1045",
                ticketTitle = "Monitor flickering",
                ticketDescription = "Screen flickers every few minutes.",
                ticketStatus = TicketStatus.inProgress,
                createdDate = new DateTime(2026, 12, 8),
                linkedAsset = monitor,
                submittedBy = maria,
                assignedTo = jordan
            };
            context.Employees.Add(maria);
            context.Employees.Add(jordan);

            context.Assets. Add(laptop);
            context.Assets. Add(monitor);


            context.Tickets.Add(openTicket);
            context.Tickets.Add(assignedTicket);
            await context.SaveChangesAsync();

            switch (testInt)
            {
                case 0:
                    {
                        await TicketToDTO_NoTechnician_TechNameIsNull(openTicket, maria);
                        break;
                    }
                case 1:
                    {
                        await AssignTechAndSave(openTicket, jordan);
                        break;
                    }
                case 2:
                    {
                        await InvalidTicketID(99, jordan); break;
                    }

                case 3:
                    {
                        await UnassignTechOnNull(assignedTicket, null); break;
                    }

                case 4:
                    {
                        await UpdateTicketTitleOnly(openTicket); break;
                    }
                case 5:
                    {
                        await BadAssetId(assignedTicket, 98); break;
                    }
                default:
                    break;
            }


        }

       
        async Task TicketToDTO_NoTechnician_TechNameIsNull(Ticket openTicket,  Employee employee)
        {

            TicketsController ticketsController = new TicketsController(context);
            var techDto = new UpdateTicketTechDTO
            {
                assignedToTechId = employee.employeeId
            };

            var result = await ticketsController.UpdateTicketTech(openTicket.ticketId, techDto);

            Assert.IsType<BadRequestResult>(result.Result);
        }

        async Task AssignTechAndSave(Ticket ticket, Employee employee) { 

           

            TicketsController ticketsController = new TicketsController(context);
            var techDto = new UpdateTicketTechDTO
            {
                assignedToTechId = employee.employeeId
            };

            var result = await ticketsController.UpdateTicketTech(ticket.ticketId, techDto);

            Assert.IsType<NoContentResult>(result.Result);
        }

        async Task InvalidTicketID(int tid, Employee employee) {

            TicketsController ticketsController = new TicketsController(context);
            var techDto = new UpdateTicketTechDTO
            {
                assignedToTechId = employee.employeeId,
            };

            var result = await ticketsController.UpdateTicketTech(tid, techDto);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        async Task UnassignTechOnNull(Ticket ticket, int? tid) {

            TicketsController ticketsController = new TicketsController(context);
            var techDto = new UpdateTicketTechDTO
            {
                assignedToTechId = tid,
            };

            await ticketsController.UpdateTicketTech(ticket.ticketId, techDto);


            var updatedTicket = await context.Tickets.Include(t => t.assignedTo).FirstOrDefaultAsync(t => t.ticketId == ticket.ticketId);

            var assignedTech = updatedTicket.assignedTo;

            Assert.Null(assignedTech);
        }

        async Task UpdateTicketTitleOnly(Ticket ticket) {


            var ticketDTO = new PatchTicketDTO
            {
                ticketTitle = "New Ticket Title"
            };

            TicketsController ticketsController = new TicketsController(context);

            await ticketsController.UpdateTicket(ticket.ticketId, ticketDTO);


            var updatedTicket = await context.Tickets.Include(t => t.assignedTo).FirstOrDefaultAsync(t => t.ticketId == ticket.ticketId);

            var newTitle = updatedTicket.ticketTitle;

            Assert.Equal("New Ticket Title", newTitle);

        }

        async Task BadAssetId(Ticket ticket,int assetId) {

            var ticketDTO = new PatchTicketDTO
            {
               linkedAssetId = assetId,
            };

            TicketsController ticketsController = new TicketsController(context);

           var result =  await ticketsController.UpdateTicket(ticket.ticketId, ticketDTO);

            Assert.IsType<BadRequestResult>(result.Result);

        }

    }
}
