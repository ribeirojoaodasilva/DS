using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RpgApi.Models;
using RpgApi.Models.Enuns;


namespace RpgApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonagensController : ControllerBase
    {
        private static List<Personagem> personagens = new List<Personagem>()
        {

            new Personagem() { Id = 1, Nome = "Frodo", PontosVida=100, Forca=17, Defesa=23, Inteligencia=33, Classe=ClasseEnum.Cavaleiro},
            new Personagem() { Id = 2, Nome = "Sam", PontosVida=100, Forca=15, Defesa=25, Inteligencia=30, Classe=ClasseEnum.Cavaleiro},
            new Personagem() { Id = 3, Nome = "Galadriel", PontosVida=100, Forca=18, Defesa=21, Inteligencia=35, Classe=ClasseEnum.Clerigo },
            new Personagem() { Id = 4, Nome = "Gandalf", PontosVida=100, Forca=18, Defesa=18, Inteligencia=37, Classe=ClasseEnum.Mago },
            new Personagem() { Id = 5, Nome = "Hobbit", PontosVida=100, Forca=20, Defesa=17, Inteligencia=31, Classe=ClasseEnum.Cavaleiro },
            new Personagem() { Id = 6, Nome = "Celeborn", PontosVida=100, Forca=21, Defesa=13, Inteligencia=34, Classe=ClasseEnum.Clerigo },
            new Personagem() { Id = 7, Nome = "Radagast", PontosVida=100, Forca=25, Defesa=11, Inteligencia=35, Classe=ClasseEnum.Mago }
        };        

        [HttpGet("Get")]
        public IActionResult GetFirst()
        {
            Personagem p = personagens[0];
            return Ok(p);
        }

        [HttpGet("GetAll")]
        public IActionResult Get()
        {
            return Ok(personagens);
        }

        [HttpGet("id")]
        public IActionResult GetSingle(int id)
        {
            return Ok(personagens.FirstOrDefault(pe => pe.Id == id));
        }

        [HttpPut]
        public IActionResult UpdatePersonagem(Personagem p)   
        {
            Personagem pernsagemAlterado = personagens.Find(pers => pers.Id == p.Id);
            pernsagemAlterado.Nome = p.Nome;
            pernsagemAlterado.PontosVida = p.PontosVida;
            pernsagemAlterado.Forca = p.Forca = p.Forca;
            pernsagemAlterado.Defesa = p.Defesa;
            pernsagemAlterado.Inteligencia = p.Inteligencia;
            pernsagemAlterado.Classe = p.Classe;

            return Ok(personagens);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            personagens. RemoveAll(pers => pers.Id == id);
             
            return Ok(personagens);
        }


        /*Buscar por nome aproximado*/
         [HttpGet("GetByNomeAproximado/{nome}")]
         public IActionResult GetByNomeAprocimado( string nome)
        {

            List<Personagem> listaBusca = personagens.FindAll(p => p.Nome.Contains(nome));
            return Ok(listaBusca);
        }

        /*Filtrando um personagem por algum critério e removendo o mesmo da lista*/
        [HttpGet("GetRemovendoMago")]  
        public IActionResult GetRemovendomagos()
         {
                Personagem pRemove = personagens.Find(p => p.Classe == ClasseEnum.Mago);
                personagens.Remove(pRemove);
                return Ok("Personagem removido: " + pRemove.Nome);
        }
        

         /*Exemplo de método Post com validação das propriedades*/
        [HttpPost]
         public IActionResult ADDPersonagem(Personagem novoPersonagem)
         {
                if (novoPersonagem.Inteligencia == 0)
                return BadRequest("Inteligencia não pode ter o valor igual a 0(zero)");

                personagens.Add(novoPersonagem);
                return Ok(personagens);
         }

    }
}

