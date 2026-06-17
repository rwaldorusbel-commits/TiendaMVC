using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;

namespace TiendaMVC.Controllers
{
    public class PedidosController : Controller
    {
        private readonly TiendaContext _context;

        public PedidosController(TiendaContext context) => _context = context;

        // LINQ to SQL: trae pedidos con producto y categoría
        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Producto)
                    .ThenInclude(p => p!.Categoria)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();

            return View(pedidos);
        }

        public async Task<IActionResult> Create()
        {
            // Solo muestra productos con stock mayor a 0
            var productosDisponibles = await _context.Productos
                .Where(p => p.Stock > 0)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            ViewBag.Productos = new SelectList(productosDisponibles, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pedido pedido)
        {
            // LINQ: calcular total automáticamente
            var producto = await _context.Productos.FindAsync(pedido.ProductoId);

            if (producto == null || producto.Stock < pedido.Cantidad)
            {
                ModelState.AddModelError("", "Stock insuficiente o producto no encontrado.");
                ViewBag.Productos = new SelectList(await _context.Productos.ToListAsync(), "Id", "Nombre");
                return View(pedido);
            }

            pedido.Total = producto.Precio * pedido.Cantidad;
            pedido.Fecha = DateTime.Now;

            producto.Stock -= pedido.Cantidad;

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Pedido creado. Total: S/ {pedido.Total:N2}";
            return RedirectToAction(nameof(Index));
        }
    }
}
