using DelivOpApp.Data;
using DelivOpApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DelivOpApp.Controllers
{
    public class DelivOpEntriesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DelivOpEntriesController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<DelivOpEntry> objDelivOpEntryList = _db.DelivOpEntries.ToList();

            return View(objDelivOpEntryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DelivOpEntry obj)
        {
            //Mètodo para que el ID del cliente sea el mismo si el RUT es igual
            // Buscar cliente existente por RUT
            var clienteExistente = _db.Clients.FirstOrDefault(c => c.RutCliente == obj.RutCliente);

            if (clienteExistente == null)
            {
                // Crear nuevo cliente
                var nuevoCliente = new Client
                {
                    RutCliente = obj.RutCliente,
                    NombreCliente = obj.NombreCliente
                };

                _db.Clients.Add(nuevoCliente);
                _db.SaveChanges();

                obj.IdCliente = nuevoCliente.IdCliente;
            }
            else
            {
                // Usar el cliente existente
                obj.IdCliente = clienteExistente.IdCliente;

                // Opcional: actualizar el nombre si cambió
                clienteExistente.NombreCliente = obj.NombreCliente;
                _db.Clients.Update(clienteExistente);
            }

            // Fecha automática si no se agrega manualmente
            if (obj.FechaPedido == default(DateTime))
            {
                obj.FechaPedido = DateTime.Now;
            }

            if (obj != null && obj.NombreCliente.Length < 3)
            {
                ModelState.AddModelError("NombreCliente", "El nombre del cliente es muy corto.");
            }
            if (ModelState.IsValid)
            {
                _db.DelivOpEntries.Add(obj); // Adds the new order/Pedido to the Database
                _db.SaveChanges(); // Saves the changes to the Database
                return RedirectToAction("Index");
            }

            return View(obj);


        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            DelivOpEntry? delivOpEntry = _db.DelivOpEntries.Find(id);

            if (delivOpEntry == null)
            {
                return NotFound();
            }

            return View(delivOpEntry);
        }

        [HttpPost]
        public IActionResult Edit(DelivOpEntry obj)
        {
            if (obj != null && obj.NombreCliente.Length < 3)
            {
                ModelState.AddModelError("NombreCliente", "El nombre del cliente es muy corto.");
            }
            if (ModelState.IsValid)
            {
                _db.DelivOpEntries.Update(obj); // Updates the order/Pedido in the Database
                _db.SaveChanges(); // Saves the changes to the Database
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            DelivOpEntry? delivOpEntry = _db.DelivOpEntries.Find(id);

            if (delivOpEntry == null)
            {
                return NotFound();
            }

            return View(delivOpEntry);
        }

        [HttpPost]
        public IActionResult Delete(DelivOpEntry obj)
        {
            
            _db.DelivOpEntries.Remove(obj); // Remove the order/Pedido from the Database
            _db.SaveChanges(); // Saves the changes to the Database
            return RedirectToAction("Index");

        }
    }
}
