using System.Diagnostics.Contracts;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("/equipment")]

public class EquipmentController : ControllerBase
{
    private readonly PostgresContext _db;

    public EquipmentController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.Equipments.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var eq = await _db.Equipments.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }

    [HttpGet("{id}/orders")]
    public async Task<IActionResult> GetHistoryOrders(string id)
    {
        if (!await _db.Equipments.AnyAsync(e => e.EquipmentNumber == id))
            return NotFound("Оборудование не найдено");

        var data = await _db.WorkOrders
            .Where(o => o.EquipmentNumber == id)
            .ToListAsync();
        return Ok(data);
    }
    [HttpGet("{id}/schedule")]
    public async Task<IActionResult> GetHistorySchedule(string id)
    {
        if (!await _db.Equipments.AnyAsync(e => e.EquipmentNumber == id))
            return NotFound("Оборудование не найдено");

        var data = await _db.Schedules
            .Where(o => o.EquipmentNumber == id)
            .ToListAsync();
        return Ok(data);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Equipment eq)
    {
             if (await _db.Equipments.AnyAsync(e => e.EquipmentNumber == eq.EquipmentNumber))
       {
        return Conflict("Оборудование с таким инвентарным номером уже существует");
       }
        _db.Equipments.Add(eq);
        await _db.SaveChangesAsync();
        return Ok();
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Equipment eq)
  {
    var old_eq = await _db.Equipments.FindAsync(id);
    if (old_eq is null) return NotFound();

    old_eq.Name = eq.Name;
    old_eq.Model = eq.Model;
    old_eq.ZavodNumber = eq.ZavodNumber;
    old_eq.CommissionDate = eq.CommissionDate;
    old_eq.WorkDate = eq.WorkDate;
    old_eq.WorkshopId = eq.WorkshopId;
    old_eq.Status = eq.Status;
    old_eq.PassportLink = eq.PassportLink;
    old_eq.Manufacturer = eq.Manufacturer;
    old_eq.GarantiaDate = eq.GarantiaDate;

    await _db.SaveChangesAsync();
    return Ok(eq);
   }
    [HttpDelete("{id}")]
     public async Task<IActionResult> Delete(string id)
   {
     var old_eq = await _db.Equipments.FindAsync(id);
     if (old_eq is null) return NotFound();

     //необязательные проверки
     if (await _db.WorkOrders.AnyAsync(o => o.EquipmentNumber == id))
     {
         return Conflict("Оборудование нельзя удалить, так как у него есть связанные заявки");
     }
     if (await _db.Schedules.AnyAsync(o => o.EquipmentNumber == id))
     {
         return Conflict("Оборудование нельзя удалить, так как у него есть связанное расписание");
     }

     _db.Equipments.Remove(old_eq);
     await _db.SaveChangesAsync();
     return NoContent();
   }
} 