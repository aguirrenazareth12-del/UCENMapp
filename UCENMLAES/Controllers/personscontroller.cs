using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UCENMLAES.Controllers
{
    internal class PersonsController
    {
        private readonly DatabaseServices _databaseServices;

        public PersonsController()
            : this(new DatabaseServices())
        {
        }

   
        internal PersonsController(DatabaseServices databaseServices)
        {
            _databaseServices = databaseServices ?? throw new ArgumentNullException(nameof(databaseServices));
        }

        public async Task<List<Models.Personas>> GetAllAsync()
        {
            return await _databaseServices.ObtenerListaPersonas();
        }

        public async Task<Models.Personas?> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            var list = await _databaseServices.ObtenerListaPersonas();
            return list.FirstOrDefault(p => p.Id == id);
        }

        public async Task<int> AddAsync(Models.Personas persona)
        {
            ArgumentNullException.ThrowIfNull(persona);
            return await _databaseServices.InsertPerson(persona);
        }

        public async Task<int> UpdateAsync(Models.Personas persona)
        {
            ArgumentNullException.ThrowIfNull(persona);
            return await _databaseServices.UpdatePerson(persona);
        }

        public async Task<int> DeleteAsync(Models.Personas persona)
        {
            ArgumentNullException.ThrowIfNull(persona);
            return await _databaseServices.DeletePerson(persona);
        }
    }
}
