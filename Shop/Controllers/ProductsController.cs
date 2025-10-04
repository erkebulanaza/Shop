using Microsoft.AspNetCore.Mvc;
using Shop.Models;
using Shop.Services;

namespace Shop.Controllers;

[ApiController]
[Route("/api/v1/[controller]")]
public class ProductsController : ControllerBase
{
    private IProductServices _services;

    public ProductsController(IProductServices productServices)
    {
        _services = productServices;
    }

    [HttpPost("create")]
    public ActionResult CreateProduct([FromForm] ProductDto product)
    {
        var create = new ProductDto
        {
            ProductCategoryId = product.ProductCategoryId, 
            ProductBrandId = product.ProductBrandId, 
            Name = product.Name.Trim(), 
            Price = product.Price, 
            Description = product.Description.Trim(),
            ImageURL = product.ImageURL
        };
        _services.Add(create);
        var productsHtml = $"{product.Name} - {product.Description} добавлен";
        string templateSuccess  = System.IO.File.ReadAllText("wwwroot/index.html");
        string htmlSuccess  = templateSuccess .Replace("@Gadgets@", productsHtml);
        Content(htmlSuccess , "text/html");
        return Redirect("/api/v1/Products/all");
    }

    [HttpGet("delete/{id}")]
    public ActionResult DeleteProduct(int id)
    {
        if (!_services.Delete(id))
        {
            return BadRequest();
        }
        return Redirect("/api/v1/Products/all");
    }

    [HttpGet("all")]
    public IActionResult GetAll()
    {
        
        string template = System.IO.File.ReadAllText("wwwroot/index.html");
        string? productsHtml  = "";
        var products = _services.GetAll();
        foreach (var product in products)
        {
                productsHtml += $@"<div class=""card"" style=""display: flex; justify-content: center; align-items: center; width:90%;"">
                <img src=""{product.ImageURL}""style=""width: 190px; alt=""{product.Name}""><div class=""card-body"">
                <h5 class=""card-title"">Наименование: {product.Name}</h5>
                <p class=""card-text"">Цена: {product.Price} тг</p>
                <p class=""card-text"">Дата добавления: {product.CreateAt.ToString()}</p>
                <a href=""/api/v1/products/get/{product.Id}"" class = ""btn btn-primary"">Детали</a></div></div>";
        }
       
        var text = template.Replace("@Gadgets@", productsHtml);
        return Content(text, "text/html");
    }

    [HttpPost("update")]
    public ActionResult UpdateProduct([FromForm] ProductDto product)
    {
       
        var update = _services.Update(product);
        if (!update)
        {
            string template = System.IO.File.ReadAllText("wwwroot/index.html");
            string html = template.Replace("@Gadgets@", "Тококго продукта не сушествует");
            return Content(html, "text/html");
        }
        return Redirect("/api/v1/Products/all");
    }

    [HttpGet("get/{id}")]
    public ActionResult GetProduct(int id)
    {
        var get = _services.Get(id);
        string template = System.IO.File.ReadAllText("wwwroot/get.html");
        string? productsHtml;
        productsHtml = $@"<div class=""card"" style=""width: 100%;""><img src=""{get.ImageURL}"" style = ""width: 200px"" alt=""{get.Name}"">
        <div class=""card-body""><h2 class=""card-title"">Наименование: {get.Name}</h2>
        <p class=""card-text"">Цена: {get.Price} тг</p> 
        <p class=""card-text"">Дата создание: {get.CreateAt}</p>
        <p class=""card-text"">Описание: {get.Description}</p>
        <p class=""card-text"">Бренд: {get.ProductBrand.Name}</p
        ><p class=""card-text"">Категория: {get.ProductCategory.Name}</p>
        <p class=""card-text"">Дата обновление: {get.UpdateDate}</p>
        <a href=""/api/v1/products/delete/{get.Id}"" class = ""btn btn-primary"">Удалить продукт</a> 
        <a href=""/update.html"" class = ""btn btn-primary"">Обновить</a></div></div>";
        var text = template.Replace("@Gadgets@", productsHtml);
        return Content(text, "text/html");
    }
}