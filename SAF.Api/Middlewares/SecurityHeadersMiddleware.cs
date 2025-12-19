namespace SAF.Api.Middlewares;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Prevenir sniffing de contenido mime
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

        // Prevenir clickjacking (no permitir que la pagina se muestre en iframes de otros sitios)
        context.Response.Headers.Append("X-Frame-Options", "DENY");

        // Proteccion XSS basica para navegadores antiguos
        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");

        // Controlar cuanta informacion de referencia se envia
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

        // Content Security Policy (CSP) basica - ajustala segun tus necesidades si sirves HTML
        // Al ser una API JSON, esto previene que se ejecuten scripts maliciosos si devolvieras HTML por error
        context.Response.Headers.Append("Content-Security-Policy", "default-src 'none'; frame-ancestors 'none';");

        // Eliminar cabeceras que revelan informacion del servidor
        context.Response.Headers.Remove("X-Powered-By");
        context.Response.Headers.Remove("Server");

        await _next(context);
    }
}
