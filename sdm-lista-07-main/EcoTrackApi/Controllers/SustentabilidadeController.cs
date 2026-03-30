using Microsoft.AspNetCore.Mvc;

namespace EcoTrackApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SustentabilidadeController : ControllerBase
    {
        private static readonly string[] Dicas = new[]
        {
            "Use transporte público ou bicicleta para reduzir emissões.",
            "Prefira lâmpadas LED e economize energia.",
            "Evite o uso excessivo de plástico descartável.",
            "Desligue aparelhos eletrônicos da tomada quando não estiver usando.",
            "Reduza o consumo de carne para diminuir sua pegada de carbono.",
            "Reutilize e recicle sempre que possível."
        };

        private static readonly Random random = new Random();

        [HttpGet]
        public IActionResult GetDica()
        {
            int index = random.Next(Dicas.Length);
            string dica = Dicas[index];

            return Ok(dica);
        }
    }
}