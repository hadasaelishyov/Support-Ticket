using Backend.DTOs;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Apis
{
    public static class TicketsApi
    {
        public static void MapTicketsApi(this WebApplication app)
        {
            var group = app.MapGroup("/api/tickets");

            group.MapPost("/", async (
                [FromForm] CreateTicketDto dto,
                ITicketService ticketService) =>
            {
                try
                {
                    var createdTicket = await ticketService.CreateTicketAsync(dto);

                    return Results.Created($"/api/tickets/{createdTicket.Id}", createdTicket);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            })
            .DisableAntiforgery();

            group.MapGet("/{id:guid}", async (
                Guid id,
                ITicketService ticketService) =>
            {
                var ticket = await ticketService.GetTicketByIdAsync(id);

                if (ticket == null)
                    return Results.NotFound("Ticket was not found.");

                return Results.Ok(ticket);
            });

            group.MapGet("/", async (
                TicketStatus? status,
                string? searchText,
                ITicketService ticketService) =>
            {
                var tickets = await ticketService.GetAllTicketsAsync(status, searchText);

                return Results.Ok(tickets);
            });

            group.MapPut("/{id:guid}/status", async (
                Guid id,
                UpdateTicketStatusDto dto,
                ITicketService ticketService) =>
            {
                var updatedTicket = await ticketService.UpdateTicketStatusAsync(id, dto);

                if (updatedTicket == null)
                    return Results.NotFound("Ticket was not found.");

                return Results.Ok(updatedTicket);
            });

            group.MapPut("/{id:guid}/resolution", async (
                Guid id,
                UpdateTicketResolutionDto dto,
                ITicketService ticketService) =>
            {
                var updatedTicket = await ticketService.UpdateTicketResolutionAsync(id, dto);

                if (updatedTicket == null)
                    return Results.NotFound("Ticket was not found.");

                return Results.Ok(updatedTicket);
            });
        }
    }
}
