# POC - CaptchaMvc.Mvc4

POC para validar o funcionamento da biblioteca **CaptchaMvc.Mvc4 v1.5.0** - mesma usada no projeto fzuy-cep.

## Objetivo

Testar a funcionalidade de captcha usando a dependência NuGet exata do fzuy-cep, sem as complexidades do projeto principal.

## Biblioteca Utilizada

- **Pacote NuGet**: CaptchaMvc.Mvc4 v1.5.0
- **Namespace**: CaptchaMvc.HtmlHelpers
- **Validação**: CaptchaMvc.CaptchaHelper.VerifyAndExpireSolution()

## Implementação

### Controller
```csharp
[HttpPost]
public ActionResult Index(CaptchaTestModel model)
{
    if (!CaptchaMvc.CaptchaHelper.VerifyAndExpireSolution(HttpContext, model.CaptchaCode))
    {
        ModelState.AddModelError("CaptchaCode", "Código do captcha inválido");
    }
    // ...
}

public ActionResult GenerateCaptcha()
{
    var handler = new CaptchaMvc.Infrastructure.CaptchaImageHandler();
    handler.ProcessRequest(System.Web.HttpContext.Current);
    return new EmptyResult();
}
```

### View
```html
@using CaptchaMvc.HtmlHelpers

@Html.Captcha("", "Digite o código da imagem", 4)
@Html.TextBoxFor(m => m.CaptchaCode)
```

## Como Usar

### Pré-requisitos
- Visual Studio 2019+
- .NET Framework 4.8
- NuGet Package Manager

### Passos

1. **Restaurar pacotes NuGet**:
   ```
   nuget restore CaptchaPOC.sln
   ```

2. **Compilar e executar**:
   - Abrir `CaptchaPOC.sln` no Visual Studio
   - Build > Rebuild Solution
   - Definir CaptchaPOC como projeto de inicialização
   - Executar (F5)

3. **Testar**:
   - Preencher nome e email
   - Digitar o código do captcha
   - Clicar "Enviar Formulário"

## Configuração

### packages.config
```xml
<package id="CaptchaMvc.Mvc4" version="1.5.0" targetFramework="net48" />
<package id="Microsoft.AspNet.Mvc" version="5.3.0" targetFramework="net48" />
```

### Web.config
- Target Framework: .NET 4.8
- MVC Version: 5.3.0
- Mesmas configurações do fzuy-cep

## Diferenças da MvcCaptchaLib

Esta POC usa **CaptchaMvc.Mvc4** (pacote NuGet oficial), não a MvcCaptchaLib local. 

**Vantagens**:
- Dependência gerenciada via NuGet
- Mesma versão do fzuy-cep
- Sem necessidade de compilar bibliotecas locais
- Configuração idêntica ao projeto principal

## Troubleshooting

Se encontrar problemas:

1. **Pacote não encontrado**: Execute `nuget restore`
2. **Erro de compilação**: Verifique se o .NET Framework 4.8 está instalado
3. **Captcha não aparece**: Verifique se a rota `/Home/GenerateCaptcha` está acessível

## Próximos Passos

Após validar que funciona:
1. Comparar com implementação do fzuy-cep
2. Identificar diferenças de configuração
3. Aplicar correções no projeto principal
