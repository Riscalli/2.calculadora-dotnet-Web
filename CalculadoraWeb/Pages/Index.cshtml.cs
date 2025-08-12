using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace CalculadoraWeb.Pages
{
    public class IndexModel : PageModel
    {
        // Propriedades vinculadas ao formulário HTML para receber os dados do usuário.
        // O atributo [BindProperty] faz com que o Razor Page vincule automaticamente
        // os valores do formulário a essas propriedades.
        [BindProperty]
        public double Numero1 { get; set; }

        [BindProperty]
        public double Numero2 { get; set; }

        [BindProperty]
        public string Operacao { get; set; }

        // Propriedades para exibir o resultado e mensagens de erro na página.
        public double Resultado { get; set; }
        public string MensagemErro { get; set; }

        // Este método é executado quando a página é acessada pela primeira vez (via GET).
        // Ele pode ser usado para inicializar valores, mas para uma calculadora simples
        // ele pode ficar vazio.
        public void OnGet()
        {
            // Inicializa a mensagem de erro para que ela não seja exibida
            MensagemErro = "";
        }

        // Este método é executado quando o formulário é enviado (via POST).
        // Ele contém a lógica principal da calculadora.
        public void OnPost()
        {
            try
            {
                // A lógica da sua calculadora original, adaptada para um ambiente web.
                // Ao invés de ler do console, usamos as propriedades preenchidas
                // pelo formulário.
                switch (Operacao)
                {
                    case "+":
                        Resultado = Numero1 + Numero2;
                        break;
                    case "-":
                        Resultado = Numero1 - Numero2;
                        break;
                    case "*":
                        Resultado = Numero1 * Numero2;
                        break;
                    case "/":
                        // Tratamento da divisão por zero.
                        if (Numero2 == 0)
                        {
                            MensagemErro = "Erro: Divisão por zero não é permitida.";
                        }
                        else
                        {
                            Resultado = Numero1 / Numero2;
                        }
                        break;
                    default:
                        MensagemErro = "Operação inválida.";
                        break;
                }
            }
            catch (Exception ex)
            {
                // Captura qualquer erro inesperado e exibe uma mensagem genérica.
                MensagemErro = $"Ocorreu um erro: {ex.Message}";
            }
        }
    }
}
