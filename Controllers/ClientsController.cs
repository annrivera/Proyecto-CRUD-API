using Dapper;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System.Data;
using TestClientsAPI.Data;
using TestClientsAPI.Models;

namespace TestClientsAPI.Controllers
{
    [ApiController]
    [Route("clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly ClientsRepository _repo;

        public ClientesController(ClientsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll()
            => Ok(_repo.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var cliente = _repo.GetById(id);
            if (cliente == null) return NotFound();
            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Clients cliente)
        {
            _repo.Create(cliente);
            return Ok("Creado");
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Clients cliente)
        {
            _repo.Update(id, cliente);
            return Ok("Actualizado");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            return Ok("Eliminado");
        }
    }

}
