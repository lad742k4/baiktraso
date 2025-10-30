using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Web.DTOs;
using ProductManagement.Web.Services.Interfaces;

namespace ProductManagement.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductsController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        // GET: /Products (Index)
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products); // View này dùng Model `Product` để hiển thị
        }

        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product); // View này dùng Model `Product`
        }

        // GET: /Products/Create
        public IActionResult Create()
        {
            return View(); // Trả về View với model rỗng
        }

        // POST: /Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Nhận vào ProductCreateDto, không phải Product
        public async Task<IActionResult> Create(ProductCreateDto productDto)
        {
            if (ModelState.IsValid)
            {
                await _productService.CreateProductAsync(productDto);
                return RedirectToAction(nameof(Index));
            }
            // Nếu lỗi, trả về form với DTO và các lỗi validation
            return View(productDto);
        }

        // GET: /Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            // Chuyển Model -> DTO để gửi ra View
            var productDto = _mapper.Map<ProductUpdateDto>(product);

            return View(productDto);
        }

        // POST: /Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Nhận vào ProductUpdateDto
        public async Task<IActionResult> Edit(int id, ProductUpdateDto productDto)
        {
            if (id != productDto.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _productService.UpdateProductAsync(productDto);
                if (!result) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            return View(productDto);
        }

        // GET: /Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return View(product); // Dùng Model `Product` để hiển thị xác nhận
        }

        // POST: /Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productService.DeleteProductAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}