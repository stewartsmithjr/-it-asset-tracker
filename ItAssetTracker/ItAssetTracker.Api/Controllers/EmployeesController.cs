using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ItAssetTracker.Api.Models;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly ItAssetTrackerContext _context;
    public EmployeesController(ItAssetTrackerContext context)
    {
        _context = context;
    }

    // GET: api/Employee
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDTO>>> GetEmployee()
    {
        return await _context.Employees.Select(employee => EmployeeToDTO(employee)).ToListAsync();
    }

    // GET: api/Employee/5
    [HttpGet("{employeeid}")]
    public async Task<ActionResult<EmployeeDTO>> GetEmployee(int employeeid)
    {
        var employee = await _context.Employees.FindAsync(employeeid);

        if (employee == null)
        {
            return NotFound();
        }

        return EmployeeToDTO(employee);
    }

    [HttpGet("role/{role}")]
    public async Task<ActionResult<EmployeeDTO>> GetEmployeesByRole(Role role)
    {
        var employees = await _context.Employees.Where(e=> e.role == role).ToListAsync();

        if (employees == null || employees.Count == 0)
        {
            return NotFound();
        }


        return Ok(employees.Select(employee => EmployeeToDTO(employee)).ToList());
    }

    // PUT: api/Employee/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{employeeid}")]
    public async Task<IActionResult> PutEmployee(int? employeeid, EmployeeDTO employeeDTO)
    {
        if (employeeid != employeeDTO.employeeId)
        {
            return BadRequest();
        }

        var employee = await _context.Employees.FindAsync(employeeid);

        if(employee == null)
        {
            return NotFound();
        }
        employee.name = employeeDTO.name;
        employee.email = employeeDTO.email;
        employee.department = employeeDTO.department;
        employee.role = employeeDTO.role;




        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmployeeExists(employeeid))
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

    // POST: api/Employee
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<EmployeeDTO>> PostEmployee(EmployeeDTO employeeDTO)
    {
        var employee = new Employee
        {
            name = employeeDTO.name,
            email = employeeDTO.email,
            department = employeeDTO.department,
            role = employeeDTO.role
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

       
        
        return CreatedAtAction("GetEmployee", new { employeeid = employee.employeeId }, EmployeeToDTO(employee));
    }
    // PATCH: api/Employee/5
    [HttpPatch("{employeeid}")]
    public async Task<ActionResult<EmployeeDTO>> UpdateEmployee(int employeeId, PatchEmployeeDTO patchEmployeeDTO)
    {
        var employee = _context.Employees.Find(employeeId);

        if (employee == null)
        {
            return BadRequest();
        }
        var updatedEmployee = new Employee
        {
            employeeId = employee.employeeId,
            name = patchEmployeeDTO.name ?? employee.name,
            email = patchEmployeeDTO.email ?? employee.email,
            department = patchEmployeeDTO.department ?? employee.department,
            role = patchEmployeeDTO.role ?? employee.role
        };

        await _context.SaveChangesAsync();
        return Ok(EmployeeToDTO(updatedEmployee));
    }

    // DELETE: api/Employee/5
    [HttpDelete("{employeeid}")]
    public async Task<IActionResult> DeleteEmployee(int? employeeid)
    {
        var employee = await _context.Employees.FindAsync(employeeid);
        if (employee == null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmployeeExists(int? employeeid)
    {
        return _context.Employees.Any(e => e.employeeId == employeeid);
    }

    private static EmployeeDTO EmployeeToDTO(Employee employee) =>
        new EmployeeDTO
        {
            employeeId = employee.employeeId,
            name = employee.name,
            email = employee.email,
            department = employee.department,
            role = employee.role
        };

  
}
