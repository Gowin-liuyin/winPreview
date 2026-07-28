namespace winPreview;

/// <summary>
/// Generates HTML that hosts Monaco Editor via CDN.
/// ponytail: CDN for now — switch to bundled assets if offline matters.
/// </summary>
public static class MonacoHost
{
    public static string GetHtml(string code, string language)
    {
        var escaped = System.Text.Encodings.Web.JavaScriptEncoder.Default.Encode(code);
        var lang = System.Net.WebUtility.HtmlEncode(language);
        return $"<!DOCTYPE html><html><head><meta charset=\"utf-8\">" +
               $"<style>body{{margin:0;padding:0;overflow:hidden}}#container{{width:100vw;height:100vh}}</style>" +
               $"<script src=\"https://cdn.jsdelivr.net/npm/monaco-editor@0.52.0/min/vs/loader.js\"></script>" +
               $"</head><body><div id=\"container\"></div><script>" +
               $"require.config({{paths:{{vs:'https://cdn.jsdelivr.net/npm/monaco-editor@0.52.0/min/vs'}}}});" +
               $"require(['vs/editor/editor/main'],function(){{" +
               $"monaco.editor.create(document.getElementById('container'),{{" +
               $"value:\"{escaped}\",language:\"{lang}\",theme:'vs-dark',readOnly:true," +
               $"minimap:{{enabled:false}},scrollBeyondLastLine:false,automaticLayout:true}});}});" +
               $"</script></body></html>";
    }
}
