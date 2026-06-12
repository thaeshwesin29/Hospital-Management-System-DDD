using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Common;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

[Authorize] 
public abstract class BaseController<TEntity, TViewModel> : Controller
    where TEntity : class
    where TViewModel : class
{
    protected readonly IBaseService<TEntity> _service;
    protected readonly IMapper _mapper;
    protected readonly string _moduleName; 

    // CLEAN CONSTRUCTOR: No more crashing metadata lines!
    protected BaseController(IBaseService<TEntity> service, IMapper mapper, string moduleName)
    {
        _service = service;
        _mapper = mapper;
        _moduleName = moduleName;
    }

    // -------------------------
    // INDEX (PAGINATED LIST)
    // -------------------------
    public virtual async Task<IActionResult> Index(int page = 1, int size = 10)
    {
        var data = await _service.ListAsync((page - 1) * size, size);
        var totalCount = await _service.CountAsync();

        if (data == null || !data.Any())
            return Content("NO DATA FOUND");

        var items = _mapper.Map<List<TViewModel>>(data);

        var vm = new ListViewModel<TViewModel>
        {
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            Items = items
        };

        return View("Index", vm);
    }

    // -------------------------
    // DETAILS
    // -------------------------
    public virtual async Task<IActionResult> Details(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var vm = _mapper.Map<TViewModel>(entity);
        return View("Details", vm);
    }

    // -------------------------
    // CREATE
    // -------------------------
    public virtual IActionResult Create() => View("Create");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Create(TViewModel vm)
    {
        if (!ModelState.IsValid)
            return View("Create", vm);

        var entity = _mapper.Map<TEntity>(vm);
        await _service.AddAsync(entity);
        await _service.SaveAsync();   

        return RedirectToAction(nameof(Index));
    }

    // -------------------------
    // EDIT
    // -------------------------
    public virtual async Task<IActionResult> Edit(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var vm = _mapper.Map<TViewModel>(entity);
        return View("Edit", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> Edit(Guid id, TViewModel vm)
    {
        if (!ModelState.IsValid)
            return View("Edit", vm);

        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        _mapper.Map(vm, entity);
        await _service.UpdateAsync(entity);
        await _service.SaveAsync();

        return RedirectToAction(nameof(Index));
    }

    // -------------------------
    // DELETE
    // -------------------------
    public virtual async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        var vm = _mapper.Map<TViewModel>(entity);
        return View("Delete", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public virtual async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return NotFound();

        await _service.RemoveAsync(entity); 
        await _service.SaveAsync();

        return RedirectToAction(nameof(Index));
    }
}