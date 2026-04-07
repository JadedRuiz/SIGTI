using AuthComponent.Core.Interfaces.Repositories;
using AuthComponent.Core.Interfaces.Services;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models.Relacion;
using AuthComponent.Shared.Models.Seguridad;
using Microsoft.Extensions.Logging;
using OtpNet;

namespace AuthComponent.Core.Services
{
    public class UserService(
        IUsuarioRepository _repository,
        ILogger<UserService> logger
    ) : IUserService
    {
        //        private clsGenerales clsGeneral = new clsGenerales();

        //        public async Task<Usuarios> GetUserIdAsync(int userId)
        //        {
        //            try
        //            {
        //                Usuarios usuario = await _context.Usuarios
        //                .Include(u => u.Menus)
        //                    .ThenInclude(m => m.Menu)
        //                .Include(u => u.Permisos)
        //                    .ThenInclude(p => p.Permiso)
        //                .FirstOrDefaultAsync(x => x.Id == userId);

        //                return usuario;
        //            } catch
        //            {
        //                throw;
        //            }
        //        }

        //        public async Task<List<MenuDto>> GetMenuByUserId(Usuarios usuario)
        //        {
        //            if (usuario.Menus == null || !usuario.Menus.Any())
        //                return new List<MenuDto>();

        //            // Ids de los menús del usuario
        //            var menuIds = usuario.Menus.Select(m => m.IdMenu).ToList();

        //            // Traemos todos los submenús en una sola query
        //            var submenus = await _context.Cat_Menus
        //                .Where(m => m.IdPadre != null && menuIds.Contains(m.IdPadre.Value))
        //                .ToListAsync();

        //            var menu = new List<MenuDto>();

        //            foreach (var menuPadre in usuario.Menus)
        //            {
        //                var menuItem = new MenuDto
        //                {
        //                    Title = menuPadre.Menu.Titulo,
        //                    Tag = menuPadre.Menu.Tag,
        //                    Icon = menuPadre.Menu.Icono,
        //                    SubMenu = submenus
        //                        .Where(s => s.IdPadre == menuPadre.IdMenu)
        //                        .Select(s => new MenuDto
        //                        {
        //                            Title = s.Titulo,
        //                            Tag = s.Tag,
        //                            Image = s.Imagen,
        //                            Description = s.Descripcion
        //                        }).ToList()
        //                };
        //                menu.Add(menuItem);
        //            }

        //            return menu;
        //        }

        public async Task<GeneralResponse<string>> CreateUserAsync(UserDto.RegisterRequest request)
        {
            // Si el registro es de un usuario administrador o interno, se requiere usuario y contraseña
            if (request.TipoUsuario != 3 && (string.IsNullOrEmpty(request.Usuario) || string.IsNullOrEmpty(request.Pwd)))
                return GeneralResponse<string>.Failure(DiccionarioMensajes.USER.UsrPwdReq);

            // Info usuario base
            var usuario = new Usuarios
            {
                Tipo = request.TipoUsuario,
                Nombres = request.Nombres,
                ApellidoPaterno = request.ApellidoPaterno ?? null,
                ApellidoMaterno = request.ApellidoMaterno ?? null,
                Usuario = request.Usuario ?? null,
                Pwd = request.Pwd != null ? BCrypt.Net.BCrypt.HashPassword(request.Pwd) : null,
                NoIntentos = 0,
                Correo = request.Correo,
                bBloqueo = false,
                PrimerLogin = true,
                DobleFactores = new List<Usuario_DobleFactor>(),
                ResetPassword = false,
                Activa = true
            };

            try
            {
                // Aquí se agrega los permisos y plataformas dependiendo del tipo de usuario
                if (request.TipoUsuario == 2)
                {
                    usuario.Plataformas = new List<Usuario_Plataforma>();
                    usuario.Menus = new List<Usuario_Menu>();
                    usuario.Permisos = new List<Usuario_Permiso>();

                    foreach (UserDto.UsuarioPlataformasDto plataforma in request.PlataformasList)
                    {
                        // Romper si no se proporciona una plataforma, ya que es requerida para usuarios administradores e internos
                        if (plataforma?.IdPlataforma == null)
                            return GeneralResponse<string>.Failure(DiccionarioMensajes.USER.PlatReq);

                        usuario?.Plataformas?.Add(new Usuario_Plataforma
                        {
                            IdPlataforma = plataforma.IdPlataforma,
                            Activo = true
                        });

                        // Añadimos el menu del usuario dependiendo de la plataforma seleccionada
                        if (plataforma.Menus != null)
                        {
                            foreach (var menu in plataforma.Menus)
                            {
                                usuario?.Menus?.Add(new Usuario_Menu
                                {
                                    IdMenu = menu.Id,
                                    Activo = true
                                });
                            }
                        }

                        // Añadimos los permisos del usuario dependiendo de la plataforma seleccionada
                        if (plataforma.Permisos != null)
                        {
                            foreach (var permiso in plataforma.Permisos)
                            {
                                usuario?.Permisos?.Add(new Usuario_Permiso
                                {
                                    IdPermiso = permiso.Id,
                                    Activo = true
                                });
                            }
                        }
                    }
                }

                // Se configura su 2FA por Correo & Recovery Codes
                var secretKey = KeyGeneration.GenerateRandomKey(20);
                var secretKeyBase32 = Base32Encoding.ToString(secretKey);

                // Codigos de recuperación
                var recoveryCodes = Enumerable.Range(0, 10)
                    .Select(c => Guid.NewGuid().ToString("N").Substring(0, 8))
                    .ToList();
                var recoveryCodesHashed = recoveryCodes.Select(code => BCrypt.Net.BCrypt.HashPassword(code)).ToList();

                // Se configura el 2FA por correo
                usuario.DobleFactores.Add(new Usuario_DobleFactor
                {
                    DobleFactorId = 1,
                    Codigo = "",
                    DtConfirmacion = DateOnly.FromDateTime(DateTime.Now),
                    Activa = true
                });

                // Se configura el 2FA por Authenticator App
                usuario.DobleFactores.Add(new Usuario_DobleFactor
                {
                    DobleFactorId = 2,
                    Codigo = secretKeyBase32,
                    DtConfirmacion = null, // Se confirma hasta que el usuario confirme su código generado en la app Authenticator
                    Activa = false // Se activa hasta que el usuario confirme su código generado en la app Authenticator
                });

                // Se configura el 2FA por códigos de recuperación
                usuario.DobleFactores.Add(new Usuario_DobleFactor
                {
                    DobleFactorId = 3,
                    Codigo = string.Join(",", recoveryCodesHashed),
                    DtConfirmacion = DateOnly.FromDateTime(DateTime.Now),
                    Activa = true
                });

                await _repository.AddUserAsync(usuario);
                await _repository.SaveChangesAsync();

                return GeneralResponse<string>.Ok(usuario.Id.ToString(), "Usuario creado correctamente");
            }
            catch (Exception ex)
            {
                // Loguear error
                logger.LogError(ex, "[UsuarioController:CreateUserAsync] Error");
                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.BDSaveError);
            }
        }

    //        public async Task<GeneralResponse<string>> UpdateUserAsync(UserDto.UpdateRequest request)
    //        {
    //            try
    //            {
    //                var currentUser = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == request.Id);

    //                if (currentUser == null)
    //                    return GeneralResponse<string>.Failure(DiccionarioMensajes.USER.NotFound);

    //                // Solo se actualizan los campos básicos, las plataformas, permisos y menús se actualizan en endpoints separados
    //                currentUser.Nombres = request.Nombres ?? currentUser.Nombres;
    //                currentUser.ApellidoPaterno = request.ApellidoPaterno ?? currentUser.ApellidoPaterno;
    //                currentUser.ApellidoMaterno = request.ApellidoMaterno ?? currentUser.ApellidoMaterno;
    //                currentUser.Correo = request.Correo ?? currentUser.Correo;
    //                currentUser.Usuario = request.Usuario ?? currentUser.Usuario;
    //                if (!string.IsNullOrEmpty(request.Pwd))
    //                    currentUser.Pwd = BCrypt.Net.BCrypt.HashPassword(request.Pwd);
    //                currentUser.ResetPassword = request.ResetPassword;
    //                currentUser.bBloqueo = request.bBloqueo;
    //                currentUser.Activa = request.Activo;

    //                await _context.SaveChangesAsync();

    //                return GeneralResponse<string>.Ok(currentUser.Id.ToString(), "Usuario actualizado correctamente");
    //            }
    //            catch
    //            {
    //                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.BDSaveError);
    //            }
    //        }

    //        public async Task<GeneralResponse<string>> UpdateUserPlataformAsync(UserDto.UserPlataformRequest request)
    //        {
    //            try
    //            {
    //                var currentUser = await _context.Usuarios
    //                    .Include(u => u.Plataformas)
    //                    .Include(u => u.Menus)
    //                        .ThenInclude(m => m.Menu)
    //                    .Include(u => u.Permisos)
    //                        .ThenInclude(p => p.Permiso)
    //                    .FirstOrDefaultAsync(u => u.Id == request.IdUsuario);

    //                if (currentUser == null)
    //                    return GeneralResponse<string>.Failure(DiccionarioMensajes.USER.NotFound);

    //                int idPlataforma = request.Plataforma.IdPlataforma;

    //                var plataformaUsuario = currentUser.Plataformas
    //                    .FirstOrDefault(p => p.IdPlataforma == idPlataforma);

    //                if (plataformaUsuario == null)
    //                {
    //                    InsertPlataformaConDetalle(currentUser, request.Plataforma);
    //                }
    //                else
    //                {
    //                    if (!plataformaUsuario.Activo)
    //                        plataformaUsuario.Activo = true;

    //                    UpsertMenusUsuario(currentUser, idPlataforma, request.Plataforma.Menus);
    //                    await UpsertPermisosUsuario(currentUser, idPlataforma, request.Plataforma.Permisos);
    //                }

    //                await _context.SaveChangesAsync();

    //                return GeneralResponse<string>.Ok(
    //                    currentUser.Id.ToString(),
    //                    "Plataforma del usuario actualizada correctamente"
    //                );
    //            }
    //            catch (Exception ex)
    //            {
    //                logger.LogError(ex, "[UserService:UpdateUserPlataformaAsync] Error");
    //                return GeneralResponse<string>.Failure(DiccionarioMensajes.GE.BDSaveError);
    //            }
    //        }

    //        #region [Métodos Privados]

    //        /// <summary>
    //        /// Inserta la plataforma junto con sus menús y permisos en una sola operación.
    //        /// Se usa cuando la plataforma no existe previamente en el usuario.
    //        /// </summary>
    //        private void InsertPlataformaConDetalle(Usuarios currentUser, UsuarioPlataformasDto plataforma)
    //        {
    //            currentUser.Plataformas.Add(new Usuario_Plataforma
    //            {
    //                IdPlataforma = plataforma.IdPlataforma,
    //                Activo = true
    //            });

    //            if (plataforma.Menus != null)
    //            {
    //                foreach (var menu in plataforma.Menus)
    //                {
    //                    currentUser.Menus.Add(new Usuario_Menu
    //                    {
    //                        IdMenu = menu.Id,
    //                        Activo = true
    //                    });
    //                }
    //            }

    //            if (plataforma.Permisos != null)
    //            {
    //                foreach (var permiso in plataforma.Permisos)
    //                {
    //                    currentUser.Permisos.Add(new Usuario_Permiso
    //                    {
    //                        IdPermiso = permiso.Id,
    //                        Activo = true
    //                    });
    //                }
    //            }
    //        }

    //        /// <summary>
    //        /// Desactiva los menús que ya no están en el request e inserta los nuevos.
    //        /// Se usa cuando la plataforma ya existe en el usuario.
    //        /// </summary>
    //        private void UpsertMenusUsuario(Usuarios currentUser, int idPlataforma, IEnumerable<UserDto.ItemIdDto> menusRequest)
    //        {
    //            var menuIdsRequest = menusRequest?
    //                .Select(m => m.Id)
    //                .ToHashSet() ?? new HashSet<int>();

    //            var menusActuales = currentUser.Menus
    //                .Where(m => m.Menu.IdPlataforma == idPlataforma)
    //                .ToList();

    //            var menuIdsActuales = menusActuales
    //                .Select(m => m.IdMenu)
    //                .ToHashSet();

    //            // Desactivar los que ya no están en el request
    //            foreach (var menuUsuario in menusActuales)
    //            {
    //                if (!menuIdsRequest.Contains(menuUsuario.IdMenu) && menuUsuario.Activo)
    //                    menuUsuario.Activo = false;
    //            }

    //            // Insertar los que no existen en el usuario
    //            foreach (var idMenu in menuIdsRequest.Except(menuIdsActuales))
    //            {
    //                currentUser.Menus.Add(new Usuario_Menu
    //                {
    //                    IdMenu = idMenu,
    //                    Activo = true
    //                });
    //            }
    //        }

    //        /// <summary>
    //        /// Desactiva los permisos que ya no están en el request e inserta los nuevos.
    //        /// Se usa cuando la plataforma ya existe en el usuario.
    //        /// </summary>
    //        private async Task UpsertPermisosUsuario(Usuarios currentUser, int idPlataforma, IEnumerable<UserDto.ItemIdDto> permisosRequest)
    //        {
    //            var permisoIdsRequest = permisosRequest?
    //                .Select(p => p.Id)
    //                .ToHashSet() ?? new HashSet<int>();

    //            var permisosIdsDePlataforma = await _context.Cat_Permisos
    //                .Where(p => p.IdPlataforma == idPlataforma)
    //                .Select(p => p.Id)
    //                .ToHashSetAsync();

    //            var permisosActuales = currentUser.Permisos
    //                .Where(p => permisosIdsDePlataforma.Contains(p.IdPermiso))
    //                .ToList();

    //            var permisoIdsActuales = permisosActuales
    //                .Select(p => p.IdPermiso)
    //                .ToHashSet();

    //            // Desactivar los que ya no están en el request
    //            foreach (var permisoUsuario in permisosActuales)
    //            {
    //                if (!permisoIdsRequest.Contains(permisoUsuario.IdPermiso) && permisoUsuario.Activo)
    //                    permisoUsuario.Activo = false;
    //            }

    //            // Insertar los que no existen en el usuario
    //            foreach (var idPermiso in permisoIdsRequest.Except(permisoIdsActuales))
    //            {
    //                currentUser.Permisos.Add(new Usuario_Permiso
    //                {
    //                    IdPermiso = idPermiso,
    //                    Activo = true
    //                });
    //            }
    //        }
    //        #endregion
    }
}
