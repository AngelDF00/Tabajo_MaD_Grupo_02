<%@ Page Language="C#" EnableSessionState="false" %>

<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.StatusCode = 500;
        Response.TrySkipIisCustomErrors = true;
        Response.Cache.SetNoStore();
    }
</script>

<!DOCTYPE html>
<html lang="<%= System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName %>">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title><%= Server.HtmlEncode((string)GetGlobalResourceObject("TextosWeb", "ErrorInternoTitulo")) %></title>
</head>
<body>
    <main>
        <h1><%= Server.HtmlEncode((string)GetGlobalResourceObject("TextosWeb", "ErrorInternoTitulo")) %></h1>
        <p><%= Server.HtmlEncode((string)GetGlobalResourceObject("TextosWeb", "ErrorInternoMensaje")) %></p>
        <p><a href="<%= ResolveUrl("~/Inicio.aspx") %>"><%= Server.HtmlEncode((string)GetGlobalResourceObject("TextosWeb", "MenuInicio")) %></a></p>
    </main>
</body>
</html>
