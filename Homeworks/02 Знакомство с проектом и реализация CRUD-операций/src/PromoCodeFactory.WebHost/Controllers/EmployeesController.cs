using Microsoft.AspNetCore.Mvc;
using PromoCodeFactory.WebHost.Mapping;
using PromoCodeFactory.WebHost.Models;

namespace PromoCodeFactory.WebHost.Controllers;

/// <summary>
/// Сотрудники
/// </summary>
public class EmployeesController(
    IRepository<Employee> employeeRepository,
    IRepository<Role> roleRepository
    ) : BaseController
{
    /// <summary>
    /// Получить данные всех сотрудников
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmployeeShortResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<EmployeeShortResponse>>> Get(CancellationToken ct)
    {
        var employees = await employeeRepository.GetAll(ct);

        var employeesModels = employees.Select(Mapper.ToEmployeeShortResponse).ToList();

        return Ok(employeesModels);
    }

    /// <summary>
    /// Получить данные сотрудника по Id
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> GetById([FromRoute] Guid id, CancellationToken ct)
    {
        var employee = await employeeRepository.GetById(id, ct);

        if (employee == null)
            return NotFound("сотрудник не найден");
        else
            return Ok(Mapper.ToEmployeeResponse(employee));
    }

    /// <summary>
    /// Создать сотрудника
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmployeeResponse>> Create([FromBody] EmployeeCreateRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var role = await roleRepository.GetById(request.RoleId, ct);
        if (role == null)
            return NotFound($"рольс id '{request.RoleId}' не найдена");

        var newEmployee = Mapper.ToEmployee(request, role);

        try
        {
            await employeeRepository.Add(newEmployee, ct);
            return Ok(Mapper.ToEmployeeResponse(newEmployee);
        } catch (Exception)
        {
            return BadRequest("не удалось создать пользователя");
        }
    }

    /// <summary>
    /// Обновить сотрудника
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeResponse>> Update(
        [FromRoute] Guid id,
        [FromBody] EmployeeUpdateRequest request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var role = await roleRepository.GetById(request.RoleId, ct);
        if (role == null)
            return NotFound($"рольс id '{request.RoleId}' не найдена");

        var employee = await employeeRepository.GetById(id, ct);
        if (employee == null)
            return NotFound($"сотрудникс id '{id}' не найден");

        employee.FirstName = request.FirstName;
        employee.LastName = request.LastName;
        employee.Email = request.Email;
        employee.Role = role;

        try
        {
            await employeeRepository.Update(employee, ct);
            return Ok();
        } catch (EntityNotFoundException)
        {
            return NotFound($"Ошибка при удалении сотрудника с id '{id}'");
        }
    }

    /// <summary>
    /// Удалить сотрудника
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken ct)
    {
        var employee = await employeeRepository.GetById(id, ct);

        if (employee == null)
            return NotFound("сотрудник не найден");
        else
        {
            try
            {
                await employeeRepository.Delete(id, ct);
                return Ok();
            } catch (EntityNotFoundException)
            {
                return NotFound($"Ошибка при удалении сотрудника с id '{id}'");
            }
        }
    }
}
