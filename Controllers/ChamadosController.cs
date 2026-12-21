using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SistemaChamadosAPI.Data;


namespace SistemaChamadosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChamadosController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public ChamadosController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
    }
}