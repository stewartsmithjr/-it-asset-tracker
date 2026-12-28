using ItAssetTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

[Route("api/[controller]")]
[ApiController]
public class AssetsController : ControllerBase
{
    private readonly ItAssetTrackerContext _context;
    public AssetsController(ItAssetTrackerContext context)
    {
        _context = context;
    }

    // GET: api/Asset
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AssetDTO>>> GetAsset()
    {
        IQueryable<Asset> query = _context.Assets.Include(a => a.assignedTo);

        if(query == null)
        {
            return NotFound();
        }

        return await query.Select(asset => AssetToDTO(asset)).ToListAsync();
    }

    // GET: api/Asset/5
    [HttpGet("{assetid}")]
    public async Task<ActionResult<AssetDTO>> GetAsset(int assetid)
    {
        var asset = await _context.Assets.Include(a => a.assignedTo).FirstOrDefaultAsync(a => a.assetId == assetid);

       
        if (asset == null)
        {
            return NotFound();
        }

        return AssetToDTO(asset);
    }
    // GET: api/Asset/tag/{assetTag}
    [HttpGet("tag/{assetTag}")]
    public async Task<ActionResult<AssetDTO>> GetAssetByTag(string assetTag)
    {
        var asset = await _context.Assets.Include(a => a.assignedTo).FirstOrDefaultAsync(a => a.assetTag == assetTag);
        if (asset == null)
        {
            return NotFound();
        }

        return AssetToDTO(asset);
    }

    // GET: api/Asset/{assetId}/tickets
    [HttpGet("{assetTag}/tickets")]
    public async Task<ActionResult<IEnumerable<TicketDTO>>> GetAssetTickets(string assetTag)
    {
        var asset = await _context.Assets.FirstOrDefaultAsync(a => a.assetTag == assetTag);

       
        if (asset== null)
        {
            return NotFound();
        }
        IQueryable<Ticket> ticketQuery = _context.Tickets.Include(t => t.linkedAsset).Include(t => t.submittedBy).Include(t => t.assignedTo).Where(t => t.linkedAsset == asset);
        if (ticketQuery == null)
        {
            return NotFound();
        }
        return await ticketQuery.Select(ticket => TicketsController.TicketToDTO(ticket)).ToListAsync();
    }

    // PUT: api/Asset/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{assetid}")]
    public async Task<IActionResult> PutAsset(int? assetid, AssetDTO assetDTO)
    {
        if (assetid != assetDTO.assetId)
        {
            return BadRequest();
        }

        var asset = await _context.Assets.FindAsync(assetid);

        if(asset == null)
        {
            return NotFound();
        }
        asset.assetTag = assetDTO.assetTag;
        asset.assetType = assetDTO.assetType;
        asset.make = assetDTO.make;
        asset.model = assetDTO.model;
        asset.purchaseDate = assetDTO.purchaseDate;
        asset.condition = assetDTO.condition;
        asset.assignedTo = assetDTO.assignedToEmployeeId.HasValue ? await _context.Employees.FindAsync(assetDTO.assignedToEmployeeId.Value) : null;

       
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AssetExists(assetid))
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

    // PATCH: api/Asset/5
    [HttpPatch("{assetId}")]
    public async Task<ActionResult<AssetDTO>> UpdateAsset(int assetId,PatchAssetDTO assetDTO)
    {
        var asset = await _context.Assets.Include(e => e.assignedTo).FirstOrDefaultAsync(a=> a.assetId== assetId);

        if(asset == null)
        {
            return NotFound();
        }

        var employee = await _context.Employees.FindAsync(assetDTO.assignedToEmployeeId);
        if (assetDTO.assignedToEmployeeId.HasValue && employee == null)
        {
            return BadRequest("Invalid employee");
        }

        asset.assetTag = assetDTO.assetTag??asset.assetTag;
        asset.assetType = assetDTO.assetType??asset.assetType;
        asset.make = assetDTO.make??asset.make;
        asset.model = assetDTO.model??asset.model;
        asset.purchaseDate = assetDTO.purchaseDate ?? asset.purchaseDate;
        asset.condition = assetDTO.condition ?? asset.condition;
        asset.assignedTo = assetDTO.assignedToEmployeeId.HasValue ? await _context.Employees.FindAsync(assetDTO.assignedToEmployeeId.Value) : asset.assignedTo;

        await _context.SaveChangesAsync();
        return Ok(AssetToDTO(asset));


    }



    // POST: api/Asset
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<AssetDTO>> PostAsset(AssetDTO assetDTO)
    {
        var asset = new Asset
        {
            assetTag = assetDTO.assetTag,
            assetType = assetDTO.assetType,
            make = assetDTO.make,
            model = assetDTO.model,
            purchaseDate = assetDTO.purchaseDate,
            condition = assetDTO.condition,
            assignedTo = assetDTO.assignedToEmployeeId.HasValue ? await _context.Employees.FindAsync(assetDTO.assignedToEmployeeId) : null
        };
            
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAsset", new { assetid = asset.assetId }, AssetToDTO(asset));
    }

    // DELETE: api/Asset/5
    [HttpDelete("{assetid}")]
    public async Task<IActionResult> DeleteAsset(int? assetid)
    {
        var asset = await _context.Assets.FindAsync(assetid);
        if (asset == null)
        {
            return NotFound();
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AssetExists(int? assetid)
    {
        return _context.Assets.Any(e => e.assetId == assetid);
    }

    private static AssetDTO AssetToDTO(Asset asset) =>
        new AssetDTO
        {
            assetId = asset.assetId,
            assetTag = asset.assetTag,
            assetType = asset.assetType,
            make = asset.make,
            model = asset.model,
            purchaseDate = asset.purchaseDate,
            condition = asset.condition,
            assignedToEmployeeId = asset.assignedTo?.employeeId,
            assignedToEmployeeName = asset.assignedTo?.name
        };

}
