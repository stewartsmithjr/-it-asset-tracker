using ItAssetTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using System.Reflection.Metadata.Ecma335;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly ItAssetTrackerContext _context;
    public TicketsController(ItAssetTrackerContext context)
    {
        _context = context;
    }

    // GET: api/Ticket
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketDTO>>> GetTicket()
    {

        IQueryable<Ticket> query = _context.Tickets.Include(t => t.linkedAsset).Include(t => t.submittedBy).Include(t => t.assignedTo);
        if(query == null)
        {
            return NotFound();
        }
        return await query.Select(ticket => TicketToDTO(ticket)).ToListAsync();
    }
    //apt/Ticket/{{ticketStatus}
    [HttpGet("status/{ticketStatus}")]
    public async Task<ActionResult<IEnumerable<TicketDTO>>> GetTicketByStatus(TicketStatus ticketStatus)
    {
       

        IQueryable<Ticket> tickets = _context.Tickets.Where(t => t.ticketStatus == ticketStatus).Include(t => t.linkedAsset).Include(t => t.submittedBy).Include(t => t.assignedTo);
       

        return await tickets.Select(ticket => TicketToDTO(ticket)).ToListAsync();
    }

    // GET: api/Ticket/5
    [HttpGet("{ticketid}")]
    public async Task<ActionResult<TicketDTO>> GetTicket(int ticketid, TicketStatus? ticketStatus)
    {
        var ticket = await _context.Tickets.Include(t => t.linkedAsset).Include(t => t.submittedBy).Include(t => t.assignedTo).FirstOrDefaultAsync(t => t.ticketId == ticketid);

        if (ticket == null)
        {
            return NotFound();
        }

        return TicketToDTO(ticket);
    }

 

    [HttpPatch("{ticketId}/status")]
    public async Task<ActionResult<TicketDTO>> ChangeTicketStatus(int ticketId, UpdateTicketStatusDTO ticketStatus)
    {
        var ticket = await _context.FindAsync<Ticket>(ticketId);
        if(ticket == null)
        {
            return NotFound();
        }
        ticket.ticketStatus = ticketStatus.ticketStatus;
        await _context.SaveChangesAsync();
        return NoContent();
    }
    // PATCH: api/Ticket/5
    [HttpPatch("{ticketId}")]
    public async Task<ActionResult<TicketDTO>> UpdateTicket(int ticketId, PatchTicketDTO ticketDTO)
    {

        var existingTicket = await _context.Tickets.Include(t => t.linkedAsset).Include(t => t.submittedBy).Include(t => t.assignedTo).FirstOrDefaultAsync(t => t.ticketId == ticketId);

        if (existingTicket == null)
        {
            return NotFound();
        }
        if (ticketDTO.submittedById.HasValue)
        {
            var submittedBy = await _context.Employees.FindAsync(ticketDTO.submittedById);

            if(submittedBy == null)
            {
                return BadRequest();
            }
            existingTicket.submittedBy = submittedBy;
        }
        if (ticketDTO.linkedAssetId.HasValue)
        {
            var linkedTo = await _context.Assets.FindAsync(ticketDTO.linkedAssetId) ;
            if(linkedTo == null)
            {
                return BadRequest();
            }
            existingTicket.linkedAsset = linkedTo;
        }

       
        if (ticketDTO.assignedToTechId.HasValue)
        {
            var assignedTO = await _context.Employees.FindAsync(ticketDTO.assignedToTechId);
            if(assignedTO == null || assignedTO.role != Role.technician)
            {
                return BadRequest();
            }
            existingTicket.assignedTo = assignedTO;
        }
       
        existingTicket.ticketTitle = ticketDTO.ticketTitle ?? existingTicket.ticketTitle;
        existingTicket.ticketDescription = ticketDTO.ticketDescription ?? existingTicket.ticketDescription;
        existingTicket.ticketStatus = ticketDTO.ticketStatus ?? existingTicket.ticketStatus;

        await _context.SaveChangesAsync();
        return NoContent();


    }

    [HttpPatch("{ticketId}/technician")]
    public async Task<ActionResult<IEnumerable<TicketDTO>>> UpdateTicketTech(int ticketId, UpdateTicketTechDTO ticketDTO)
    {
        var ticket = await _context.Tickets.Include(t => t.assignedTo).FirstOrDefaultAsync(t => t.ticketId == ticketId);

        if(ticket == null)
        {
            return NotFound();
        }
        if(ticketDTO.assignedToTechId == null)
        {
            ticket.assignedTo = null;
        }
        else
        {

            var assignedTO = await _context.Employees.FindAsync(ticketDTO.assignedToTechId);
            if (assignedTO == null || assignedTO.role != Role.technician)
            {
                return BadRequest();
            }
            ticket.assignedTo = assignedTO;
        }
       
        await _context.SaveChangesAsync();
        return NoContent();
    }
    // POST: api/Ticket
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<TicketDTO>> PostTicket(TicketDTO ticketDTO)
    {
       

        var linkedAsset = await _context.Assets.FindAsync(ticketDTO.linkedAssetId);
        var submitteBy = await _context.Employees.FindAsync(ticketDTO.submittedById);
        var assignedTo = ticketDTO.assignedToTechId.HasValue ? await _context.Employees.FindAsync(ticketDTO.assignedToTechId.Value) : null;
        if (linkedAsset == null || submitteBy == null ){
            return BadRequest();
        }

        if(ticketDTO.assignedToTechId.HasValue && (assignedTo == null || assignedTo.role != Role.technician))
        {
            return BadRequest("Assigned employee must be a technician.");
        }
      

       
        var ticketItem = new Ticket
        {
            ticketNumber = ticketDTO.ticketNumber,
            ticketTitle = ticketDTO.ticketTitle,
            ticketDescription = ticketDTO.ticketDescription,
            ticketStatus = ticketDTO.ticketStatus ?? TicketStatus.open,
            createdDate = ticketDTO.createdDate,
            linkedAsset = linkedAsset,
            submittedBy = submitteBy,
            assignedTo = assignedTo
        };
        _context.Tickets.Add(ticketItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetTicket", new { ticketid = ticketItem.ticketId }, TicketToDTO(ticketItem));
    }

  
    // DELETE: api/Ticket/5
    [HttpDelete("{ticketid}")]
    public async Task<IActionResult> DeleteTicket(int? ticketid)
    {
        var ticket = await _context.Tickets.FindAsync(ticketid);
        if (ticket == null)
        {
            return NotFound();
        }

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TicketExists(int? ticketid)
    {
        return _context.Tickets.Any(e => e.ticketId == ticketid);
    }

    public static TicketDTO TicketToDTO(Ticket ticket) =>
        new TicketDTO
        {
            ticketId = ticket.ticketId,
            ticketNumber = ticket.ticketNumber,
            ticketTitle = ticket.ticketTitle,
            ticketDescription = ticket.ticketDescription,
            ticketStatus = ticket.ticketStatus,
            createdDate = ticket.createdDate,
            linkedAssetId = ticket.linkedAsset.assetId,
            linkedAssetTag = ticket.linkedAsset.assetTag,
            submittedById = ticket.submittedBy.employeeId,
            submittedByName = ticket.submittedBy.name,
            assignedToTechId = ticket.assignedTo?.employeeId,
            assignedToTechName = ticket.assignedTo?.name
        };

    


    
}
