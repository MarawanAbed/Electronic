using Electronic.BLL.DTOs;
using Electronic.BLL.Services.Abstract;
using Electronic.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Electronic.Presentation.Controllers;

public class DevicesController(IDeviceService deviceService, IDeviceCategoryService categoryService) : Controller
{

    // GET: /Devices
    public async Task<IActionResult> Index()
    {
        var devices = await deviceService.GetAllDevicesAsync();
        return View(devices);
    }

    // GET: /Devices/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var device = await deviceService.GetDeviceByIdAsync(id);
        if (device == null) return NotFound();

        var viewModel = new DeviceDetailsViewModel
        {
            Id = device.Id,
            DeviceName = device.DeviceName,
            AcquisitionDate = device.AcquisitionDate,
            Memo = device.Memo,
            CategoryName = device.DeviceCategoryName,
            PropertyValues = device.PropertyValues.Select(p => new PropertyValueDisplayModel
            {
                PropertyName = p.PropertyName,
                Value = p.Value
            }).ToList()
        };

        return View(viewModel);
    }

    // GET: /Devices/Create
    public async Task<IActionResult> Create()
    {
        var categories = await categoryService.GetAllCategoriesAsync();

        var viewModel = new DeviceFormViewModel
        {
            AcquisitionDate = DateTime.Now,
            Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.CategoryName
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: /Devices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DeviceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await categoryService.GetAllCategoriesAsync();
            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.CategoryName
            }).ToList();

            return View(model);
        }

        var dto = new DeviceDTO
        {
            DeviceName = model.DeviceName,
            AcquisitionDate = model.AcquisitionDate,
            Memo = model.Memo,
            DeviceCategoryId = model.DeviceCategoryId,
            PropertyValues = model.PropertyValues.Select(p => new DevicePropertyValueDTO
            {
                PropertyItemId = p.PropertyItemId,
                Value = p.Value
            }).ToList()
        };

        await deviceService.AddDeviceAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Devices/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var device = await deviceService.GetDeviceByIdAsync(id);
        if (device == null) return NotFound();

        var categories = await categoryService.GetAllCategoriesAsync();

        var viewModel = new DeviceFormViewModel
        {
            Id = device.Id,
            DeviceName = device.DeviceName,
            AcquisitionDate = device.AcquisitionDate,
            Memo = device.Memo,
            DeviceCategoryId = device.DeviceCategoryId,
            Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.CategoryName
            }).ToList(),
            PropertyValues = device.PropertyValues.Select(p => new PropertyValueInputModel
            {
                PropertyItemId = p.PropertyItemId,
                PropertyName = p.PropertyName,
                Value = p.Value
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: /Devices/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DeviceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await categoryService.GetAllCategoriesAsync();
            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.CategoryName
            }).ToList();

            return View(model);
        }

        var dto = new DeviceDTO
        {
            Id = model.Id,
            DeviceName = model.DeviceName,
            AcquisitionDate = model.AcquisitionDate,
            Memo = model.Memo,
            DeviceCategoryId = model.DeviceCategoryId,
            PropertyValues = model.PropertyValues.Select(p => new DevicePropertyValueDTO
            {
                PropertyItemId = p.PropertyItemId,
                Value = p.Value
            }).ToList()
        };

        await deviceService.UpdateDeviceAsync(dto);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Devices/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var device = await deviceService.GetDeviceByIdAsync(id);
        if (device == null) return NotFound();

        return View(device);
    }

    // POST: /Devices/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await deviceService.DeleteDeviceAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // AJAX: Get properties by category
    [HttpGet]
    public async Task<IActionResult> GetPropertiesByCategory(int categoryId)
    {
        var category = await categoryService.GetByIdAsync(categoryId);
        if (category == null) return NotFound();

        return Json(category.Properties);
    }
}