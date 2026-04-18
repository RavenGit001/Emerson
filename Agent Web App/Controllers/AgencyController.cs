using Agent_Web_App.Data;
using Agent_Web_App.Models;
using Agent_Web_App.RequestDto;
using Agent_Web_App.ResponseDto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agent_Web_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgencyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AgencyController(AppDbContext context)
        {
            _context = context;
        }

        //For testing purposes only
        [HttpPost("bulk")]
        public async Task<IActionResult> CreateBulk(List<AgencyRequestDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                return BadRequest(new { message = "No data provided" });

            var agencies = dtos.Select(dto => new Agency
            {
                AgencyName = dto.AgencyName,
                PlsAgencyNumber = dto.PlsAgencyNumber,
                HwidPls = dto.HwidPls,
                Address = dto.Address,
                StartOfOperations = dto.StartOfOperations,
                RftiDate = dto.RftiDate,
                AaFrom = dto.AaFrom,
                AaTo = dto.AaTo,
                AaMonth = dto.AaMonth,
                SuretyBondFrom = dto.SuretyBondFrom,
                SuretyBondTo = dto.SuretyBondTo,
                SbMonth = dto.SbMonth,
                SbPolicyNumber = dto.SbPolicyNumber,
                OrDate = dto.OrDate,
                OrNumber = dto.OrNumber,
                Status = dto.Status,
                Type = dto.Type,
                Municipality = dto.Municipality,
                Tin = dto.Tin,
                ContactNo = dto.ContactNo,
                CivilStatus = dto.CivilStatus,
                Occupation = dto.Occupation,
                Birthdate = dto.Birthdate,
                Gender = dto.Gender,
                Zipcode = dto.Zipcode,
                Email = dto.Email,
                MiddleName = dto.MiddleName,
                AaDateSigned = dto.AaDateSigned,
                TransferOfSiteHistory = dto.TransferOfSiteHistory,
                TransferOfOwnershipHistory = dto.TransferOfOwnershipHistory,
                BlockingUnblocking = dto.BlockingUnblocking,
                Remarks = dto.Remarks,
                No = dto.No
            }).ToList();

            _context.Agencies.AddRange(agencies);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{agencies.Count} agencies created successfully" });
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create(AgencyRequestDto dto)
        {
            var agency = new Agency
            {
                AgencyName = dto.AgencyName,
                PlsAgencyNumber = dto.PlsAgencyNumber,
                HwidPls = dto.HwidPls,
                Address = dto.Address,
                StartOfOperations = dto.StartOfOperations,
                RftiDate = dto.RftiDate,
                AaFrom = dto.AaFrom,
                AaTo = dto.AaTo,
                AaMonth = dto.AaMonth,
                SuretyBondFrom = dto.SuretyBondFrom,
                SuretyBondTo = dto.SuretyBondTo,
                SbMonth = dto.SbMonth,
                SbPolicyNumber = dto.SbPolicyNumber,
                OrDate = dto.OrDate,
                OrNumber = dto.OrNumber,
                Status = dto.Status,
                Type = dto.Type,
                Municipality = dto.Municipality,
                Tin = dto.Tin,
                ContactNo = dto.ContactNo,
                CivilStatus = dto.CivilStatus,
                Occupation = dto.Occupation,
                Birthdate = dto.Birthdate,
                Gender = dto.Gender,
                Zipcode = dto.Zipcode,
                Email = dto.Email,
                MiddleName = dto.MiddleName,
                AaDateSigned = dto.AaDateSigned,
                TransferOfSiteHistory = dto.TransferOfSiteHistory,
                TransferOfOwnershipHistory = dto.TransferOfOwnershipHistory,
                BlockingUnblocking = dto.BlockingUnblocking,
                Remarks = dto.Remarks,
                No = dto.No
            };

            _context.Agencies.Add(agency);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Agency created successfully" });
        }

        // GET ALL (with simple search)
        [HttpGet]
        public async Task<ActionResult<PagedResult<AgencyResponseDto>>> GetAgencies(
    int pageNumber = 1,
    int pageSize = 10,
    string? search = null,
    string? status = null)
        {
            var query = _context.Agencies.AsQueryable();

            // 🔍 Search by Agency Name
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a => a.AgencyName.Contains(search));
            }

            // 🎯 Filter by Status
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(a => a.AgencyName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AgencyResponseDto
                {
                    AgencyName = a.AgencyName,
                    PlsAgencyNumber = a.PlsAgencyNumber,
                    HwidPls = a.HwidPls,
                    Address = a.Address,
                    Id = a.Id
                })
                .ToListAsync();

            var result = new PagedResult<AgencyResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var agency = await _context.Agencies
                .Where(a => a.Id == id)
                .Select(a => new AgencyResponseDto
                {
                    Id = a.Id,
                    AgencyName = a.AgencyName,
                    PlsAgencyNumber = a.PlsAgencyNumber,
                    HwidPls = a.HwidPls,
                    Address = a.Address,
                    StartOfOperations = a.StartOfOperations,
                    RftiDate = a.RftiDate,
                    AaFrom = a.AaFrom,
                    AaTo = a.AaTo,
                    AaMonth = a.AaMonth,
                    SuretyBondFrom = a.SuretyBondFrom,
                    SuretyBondTo = a.SuretyBondTo,
                    SbMonth = a.SbMonth,
                    SbPolicyNumber = a.SbPolicyNumber,
                    OrDate = a.OrDate,
                    OrNumber = a.OrNumber,
                    AaDateSigned = a.AaDateSigned,
                    Status = a.Status,
                    Type = a.Type,
                    Municipality = a.Municipality,
                    Tin = a.Tin,
                    ContactNo = a.ContactNo,
                    CivilStatus = a.CivilStatus,
                    Occupation = a.Occupation,
                    Birthdate = a.Birthdate,
                    Gender = a.Gender,
                    Zipcode = a.Zipcode,
                    Email = a.Email,
                    MiddleName = a.MiddleName,
                    TransferOfSiteHistory = a.TransferOfSiteHistory,
                    TransferOfOwnershipHistory = a.TransferOfOwnershipHistory,
                    BlockingUnblocking = a.BlockingUnblocking,
                    Remarks = a.Remarks,
                    No = a.No
                })
                .FirstOrDefaultAsync();

            if (agency == null)
                return NotFound();

            return Ok(agency);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AgencyRequestDto dto)
        {
            var agency = await _context.Agencies.FindAsync(id);

            if (agency == null)
                return NotFound();

            agency.AgencyName = dto.AgencyName;
            agency.PlsAgencyNumber = dto.PlsAgencyNumber;
            agency.HwidPls = dto.HwidPls;
            agency.Address = dto.Address;

            agency.StartOfOperations = dto.StartOfOperations;
            agency.RftiDate = dto.RftiDate;
            agency.AaFrom = dto.AaFrom;
            agency.AaTo = dto.AaTo;
            agency.AaMonth = dto.AaMonth;

            agency.SuretyBondFrom = dto.SuretyBondFrom;
            agency.SuretyBondTo = dto.SuretyBondTo;
            agency.SbMonth = dto.SbMonth;
            agency.SbPolicyNumber = dto.SbPolicyNumber;

            agency.OrDate = dto.OrDate;
            agency.OrNumber = dto.OrNumber;

            agency.Status = dto.Status;
            agency.Type = dto.Type;
            agency.Municipality = dto.Municipality;
            agency.Tin = dto.Tin;
            agency.ContactNo = dto.ContactNo;
            agency.CivilStatus = dto.CivilStatus;
            agency.Occupation = dto.Occupation;
            agency.Birthdate = dto.Birthdate;
            agency.Gender = dto.Gender;
            agency.Zipcode = dto.Zipcode;
            agency.Email = dto.Email;
            agency.MiddleName = dto.MiddleName;

            agency.AaDateSigned = dto.AaDateSigned;

            agency.TransferOfSiteHistory = dto.TransferOfSiteHistory;
            agency.TransferOfOwnershipHistory = dto.TransferOfOwnershipHistory;
            agency.BlockingUnblocking = dto.BlockingUnblocking;
            agency.Remarks = dto.Remarks;
            agency.No = dto.No;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Agency updated successfully" });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var agency = await _context.Agencies.FindAsync(id);

            if (agency == null)
                return NotFound();

            _context.Agencies.Remove(agency);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Agency deleted successfully" });
        }
    }
}
