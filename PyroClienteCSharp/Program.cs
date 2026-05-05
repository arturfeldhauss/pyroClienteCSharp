using System.Net.Http;
using System.Text;
using System.Xml;

HttpClient http = new HttpClient();
string serverUrl = "http://localhost:8000/";

Console.WriteLine("\n<<<<< teste função validaCPF() >>>>>>>>>");
Console.Write("Digite um CPF para validar (com ou sem pontuação): ");
var cpf = Console.ReadLine()!.Trim();
var valido = await Chamar("validaCPF", cpf);
Console.WriteLine(valido?.ToString() == "True" ? "CPF válido!" : "CPF inválido!");

async Task<object?> Chamar(string metodo, params object[] args)
{
    var xml = MontarRequisicao(metodo, args);
    var conteudo = new StringContent(xml, Encoding.UTF8, "text/xml");
    var resposta = await http.PostAsync(serverUrl, conteudo);
    var xmlResposta = await resposta.Content.ReadAsStringAsync();
    return ParsearResposta(xmlResposta);
}

string MontarRequisicao(string metodo, object[] args)
{
    var sb = new StringBuilder();
    sb.Append("<?xml version='1.0'?><methodCall><methodName>");
    sb.Append(metodo);
    sb.Append("</methodName><params>");
    foreach (var arg in args)
    {
        sb.Append("<param><value><string>");
        sb.Append(arg);
        sb.Append("</string></value></param>");
    }
    sb.Append("</params></methodCall>");
    return sb.ToString();
}

object? ParsearResposta(string xml)
{
    var doc = new XmlDocument();
    doc.LoadXml(xml);
    var valueNode = doc.SelectSingleNode("//methodResponse/params/param/value");
    if (valueNode == null) return null;

    var filho = valueNode.FirstChild;
    if (filho == null) return valueNode.InnerText;

    return filho.Name switch
    {
        "boolean" => filho.InnerText == "1",
        "int" or "i4" => int.Parse(filho.InnerText),
        _ => filho.InnerText
    };
}
