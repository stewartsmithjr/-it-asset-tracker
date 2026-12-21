using ItAssetTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

    // PUT: api/Ticket/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{ticketid}")]
    public async Task<IActionResult> PutTicket(int? ticketid, TicketDTO ticket)
    {
        if (ticketid != ticket.ticketId)
        {
            return BadRequest();
        }

        _context.Entry(ticket).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TicketExists(ticketid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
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
        var ticket = await _context.Tickets.FindAsync(ticketId);
        
        if(ticket == null)
        {
            return NotFound();
        }


        var linkedAsset = await _context.Assets.FindAsync(ticketDTO.linkedAssetId);

        var submittedBy = await _context.Employees.FindAsync(ticketDTO.submittedById);

        if(linkedAsset == null || submittedBy == null)
        {
            return BadRequest("Invalid linked asset or employee IDs.");
        }
        new Ticket
        {
            ticketNumber = ticketDTO.ticketNumber ?? ticket.ticketNumber,
            ticketTitle = ticketDTO.ticketTitle ?? ticket.ticketTitle,
            ticketDescription = ticketDTO.ticketDescription ?? ticket.ticketDescription,
            ticketStatus = ticketDTO.ticketStatus ?? ticket.ticketStatus,
            linkedAsset = linkedAsset ?? ticket.linkedAsset,
            submittedBy = submittedBy?? ticket.submittedBy,
            assignedTo = ticketDTO.assignedToTechId.HasValue ? await _context.Employees.FindAsync(ticketDTO.assignedToTechId.Value) : ticket.assignedTo
        };

        await _context.SaveChangesAsync();
        return Ok(TicketToDTO(ticket));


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
        
            ticket.assignedTo = ticketDTO.assignedToTechId.HasValue ? await _context.Employees.FindAsync(ticketDTO.assignedToTechId.Value) : ticket.assignedTo;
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

        if(linkedAsset == null || submitteBy == null || (ticketDTO.assignedToTechId.HasValue && assignedTo == null))
        {
            return BadRequest("Invalid linked asset or employee IDs.");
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

    [HttpPost("{ticketId}/create")]
    public async Task<ActionResult<TicketDTO>> CreateTicket(int ticketId, TicketDTO ticketDTO)
    {
        var linkedAsset = await _context.Assets.FindAsync(ticketDTO.linkedAssetId);
        var submittedBy = await _context.Employees.FindAsync(ticketDTO.submittedById);
        var assignedTo = ticketDTO.assignedToTechId.HasValue ? await _context.Employees.FindAsync(ticketDTO.assignedToTechId.Value) : null;

        if (linkedAsset == null || submittedBy == null || (ticketDTO.assignedToTechId.HasValue && assignedTo == null))
        {
            return BadRequest("Invalid linked asset or employee IDs.");
        }

        string ticketNumber = $"T-{ticketId:D3}"; // Generate ticket number based on ticketId

        var ticketItem = new Ticket
        {
            ticketNumber = ticketNumber,
            ticketTitle = ticketDTO.ticketTitle,
            ticketDescription = ticketDTO.ticketDescription,
            ticketStatus =  TicketStatus.open,
            createdDate = DateTime.UtcNow,
            linkedAsset = linkedAsset,
            submittedBy = submittedBy,
            assignedTo = assignedTo
        };

        await _context.Tickets.AddAsync(ticketItem);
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

    private static TicketDTO TicketToDTO(Ticket ticket) =>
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
