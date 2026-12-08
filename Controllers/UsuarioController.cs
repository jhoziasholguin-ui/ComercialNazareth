using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Models;
using ComercialNazareth.Models.ViewModels;

namespace ComercialNazareth.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(
            IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        // ==========================================
        // INDEX
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Usuario> usuarios =
                await _usuarioRepository.ListarAsync();

            return View(usuarios);
        }

        // ==========================================
        // DETALLES
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            Usuario? usuario =
                await _usuarioRepository.ObtenerPorIdAsync(id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // ==========================================
        // REGISTRAR - GET
        // ==========================================

        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        // ==========================================
        // REGISTRAR - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            RegistrarUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Usuario? usuarioExistente =
                await _usuarioRepository.ObtenerPorEmailAsync(
                    model.Email
                );

            if (usuarioExistente != null)
            {
                ModelState.AddModelError(
                    "Email",
                    "El correo electrónico ya está registrado."
                );

                return View(model);
            }

            Usuario usuario = new Usuario
            {
                Nombres = model.Nombres,
                Apellidos = model.Apellidos,
                Email = model.Email,
                IdRol = model.IdRol,
                Estado = true,
                FechaCreacion = DateTime.Now
            };

            usuario.PasswordHash =
                _passwordHasher.HashPassword(
                    usuario,
                    model.Password
                );

            await _usuarioRepository.RegistrarAsync(usuario);

            TempData["Mensaje"] =
                "Usuario registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // EDITAR - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Usuario? usuario =
                await _usuarioRepository.ObtenerPorIdAsync(id);

            if (usuario == null)
                return NotFound();

            var model = new EditarUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nombres = usuario.Nombres,
                Apellidos = usuario.Apellidos,
                Email = usuario.Email,
                IdRol = usuario.IdRol,
                Estado = usuario.Estado
            };

            return View(model);
        }

        // ==========================================
        // EDITAR - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            EditarUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Usuario? usuario =
                await _usuarioRepository.ObtenerPorIdAsync(
                    model.IdUsuario
                );

            if (usuario == null)
                return NotFound();

            // Verificar que el email no pertenezca
            // a otro usuario.
            Usuario? usuarioEmail =
                await _usuarioRepository.ObtenerPorEmailAsync(
                    model.Email
                );

            if (usuarioEmail != null &&
                usuarioEmail.IdUsuario != model.IdUsuario)
            {
                ModelState.AddModelError(
                    "Email",
                    "El correo electrónico ya está registrado."
                );

                return View(model);
            }

            usuario.Nombres = model.Nombres;
            usuario.Apellidos = model.Apellidos;
            usuario.Email = model.Email;
            usuario.IdRol = model.IdRol;
            usuario.Estado = model.Estado;
            usuario.FechaActualizacion = DateTime.Now;

            // Solo cambiar contraseña si el usuario
            // escribió una nueva.
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                usuario.PasswordHash =
                    _passwordHasher.HashPassword(
                        usuario,
                        model.Password
                    );
            }

            await _usuarioRepository.ActualizarAsync(usuario);

            TempData["Mensaje"] =
                "Usuario actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // ELIMINAR LÓGICO
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _usuarioRepository.DesactivarUsuarioAsync(id);

            TempData["Mensaje"] =
                "Usuario desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // REACTIVAR
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivate(int id)
        {
            await _usuarioRepository.ReactivarUsuarioAsync(id);

            TempData["Mensaje"] =
                "Usuario reactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}