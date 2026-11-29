using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace PymeCafe.Controllers;

[ApiController]
[Route("api/Auth")]
public class AuthAPIController : ControllerBase
{
    private readonly string cadena;
    public AuthAPIController(IConfiguration cfg) { cadena = cfg.GetConnectionString("cn"); }

    public class LoginDto { public string Correo { get; set; } = ""; public string Contrasena { get; set; } = ""; public bool Recordar { get; set; } }

    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        using var cn = new SqlConnection(cadena);
        using var cmd = new SqlCommand("VerificarLogin", cn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("CorreoElectronico", dto.Correo);
        cmd.Parameters.AddWithValue("Contraseña", Sha256(dto.Contrasena));
        var pRes = new SqlParameter("Resultado", SqlDbType.VarChar, 250) { Direction = ParameterDirection.Output };
        var pId = new SqlParameter("UserID", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var pTip = new SqlParameter("TipoUsuario", SqlDbType.NVarChar, 50) { Direction = ParameterDirection.Output };
        cmd.Parameters.Add(pRes); cmd.Parameters.Add(pId); cmd.Parameters.Add(pTip);
        cn.Open(); cmd.ExecuteNonQuery();
        var res = Convert.ToString(cmd.Parameters["Resultado"].Value);
        if (res != "Inicio de sesión exitoso") return Unauthorized(new { ok = false, mensaje = "Credenciales inválidas" });
        HttpContext.Session.SetInt32("UserId", Convert.ToInt32(cmd.Parameters["UserID"].Value));
        HttpContext.Session.SetString("CorreoElectronico", dto.Correo);
        HttpContext.Session.SetString("TipoUsuario", Convert.ToString(cmd.Parameters["TipoUsuario"].Value) ?? "");
        return Ok(new { ok = true, tipo = Convert.ToString(cmd.Parameters["TipoUsuario"].Value) ?? "" });
    }

    static string Sha256(string s)
    {
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-", "").ToLowerInvariant();
    }
}
