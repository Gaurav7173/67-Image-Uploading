using System;
using ImageUploading.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ImageUploading.Controllers;

public class ProductController : Controller
{

    imageDBContext context;
    IWebHostEnvironment env;
    public ProductController(imageDBContext context, IWebHostEnvironment env)
    {
        this.context = context;
        this.env = env;

    }
    public IActionResult Index()
    {
        return View(context.Products.ToList());
    }

    public IActionResult AddProduct()
    {
        return View();
    }
    [HttpPost]
    public IActionResult AddProduct(ProductViewModel prod)
    {
        string fileName="";
        if (prod.Photo != null)
        {
            var ext=Path.GetExtension(prod.Photo.FileName);
            var size=prod.Photo.Length;
            if(ext.Equals(".png")||ext.Equals(".jpg")||ext.Equals(".jpeg"))
            {
                if(size<=1000000)
                {
                    string folder = Path.Combine(env.WebRootPath, "Images");
                    fileName = Guid.NewGuid().ToString() + "_" + prod.Photo.FileName;
                    string filepath = Path.Combine(folder, fileName);
                    prod.Photo.CopyTo(new FileStream(filepath, FileMode.Create));
                    Product p = new Product()
                    {
                        Name = prod.Name,
                        Price = prod.Price,
                        ImaagePath = fileName

                    };
                    context.Products.Add(p);
                    context.SaveChanges();
                    TempData["Success"] = "Product added successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["size_error"]="image must be 1 mb";
                }
            }
            else
            {
                TempData["Ext_Error"]="Only jpg jpeg and png images allowes";
            }

        }
        return View();
    }

}
