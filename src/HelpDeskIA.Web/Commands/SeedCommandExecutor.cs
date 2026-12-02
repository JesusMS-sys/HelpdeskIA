using HelpDeskIA.Entidades;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA.Web.Commands;

public sealed class SeedCommandExecutor(
    RoleManager<Rol> roleManager,
    UserManager<Usuario> userManager,
    ILogger<SeedCommandExecutor> logger)
{
    public async Task<int> ExecuteAsync(string[] args, CancellationToken cancellationToken)
    {
        if (args.Length == 0)
        {
            return 0;
        }

        if (args[0].Equals("seed:roles", StringComparison.OrdinalIgnoreCase))
        {
            return await SeedRolesAsync(cancellationToken);
        }

        if (args[0].Equals("seed:admin", StringComparison.OrdinalIgnoreCase))
        {
            return await SeedAdminAsync(args, cancellationToken);
        }

        return 0;
    }

    private async Task<int> SeedRolesAsync(CancellationToken cancellationToken)
    {
        foreach (var roleName in new[] { "Usuario", "Administrador" })
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new Rol { Name = roleName });
            if (!result.Succeeded)
            {
                logger.LogWarning("No se pudo crear el rol {RoleName}", roleName);
                return 1;
            }
        }

        Console.WriteLine("Roles sembrados correctamente.");
        return 0;
    }

    private async Task<int> SeedAdminAsync(string[] args, CancellationToken cancellationToken)
    {
        var email = args.Length > 1 ? args[1] : ReadRequiredValue("Correo del administrador:");
        if (string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("El correo del administrador es obligatorio.");
            return 1;
        }

        Console.Write("Contraseña del administrador: ");
        var password = ReadMaskedPassword();
        Console.WriteLine();

        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("La contraseña del administrador es obligatoria.");
            return 1;
        }

        var administratorRole = await roleManager.FindByNameAsync("Administrador");
        if (administratorRole == null)
        {
            Console.WriteLine("Ejecute primero seed:roles.");
            return 1;
        }

        var usuario = await userManager.FindByEmailAsync(email);
        if (usuario == null)
        {
            usuario = new Usuario
            {
                NombreCompleto = "Administrador",
                Email = email,
                UserName = email,
            };

            var createResult = await userManager.CreateAsync(usuario, password);
            if (!createResult.Succeeded)
            {
                Console.WriteLine("No se pudo crear el administrador.");
                return 1;
            }
        }

        if (!await userManager.IsInRoleAsync(usuario, "Administrador"))
        {
            var roleResult = await userManager.AddToRoleAsync(usuario, "Administrador");
            if (!roleResult.Succeeded)
            {
                Console.WriteLine("No se pudo asignar el rol Administrador.");
                return 1;
            }
        }

        Console.WriteLine("Administrador listo.");
        return 0;
    }

    private static string ReadRequiredValue(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    private static string ReadMaskedPassword()
    {
        var password = new System.Text.StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }

        return password.ToString();
    }
}
