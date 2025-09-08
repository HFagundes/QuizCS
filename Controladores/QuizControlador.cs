using Microsoft.AspNetCore.Mvc;
using QuizCS.Modelos;

namespace QuizCS.Controladores
{
    public class QuizControlador : Controller
    {
        private static List<Pergunta> perguntas = new List<Pergunta>
        {
            new Pergunta {
                Texto = "Qual mapa clássico de bomb site é famoso no CS?",
                Opcoes = new[] { "Inferno", "Mirage", "Dust II", "Nuke" },
                RespostaCorreta = 2
            },
            new Pergunta {
                Texto = "Qual arma é famosa por um tiro certeiro na cabeça?",
                Opcoes = new[] { "AK-47", "M4A1", "AWP", "Desert Eagle" },
                RespostaCorreta = 2
            },
            new Pergunta {
                Texto = "Qual país é referência no cenário competitivo de CS?",
                Opcoes = new[] { "Brasil", "Suécia", "Japão", "Canadá" },
                RespostaCorreta = 1
            }
        };

        public IActionResult Inicio()
        {
            return View();
        }

        public IActionResult Perguntas()
        {
            return View(perguntas);
        }

        [HttpPost]
        public IActionResult Resultado(int[] respostas)
        {
            int pontos = 0;
            if (respostas != null)
            {
                for (int i = 0; i < respostas.Length; i++)
                {
                    if (respostas[i] == perguntas[i].RespostaCorreta)
                        pontos++;
                }
            }
            ViewBag.Pontos = pontos;
            ViewBag.Total = perguntas.Count;
            return View();
        }
    }
}
