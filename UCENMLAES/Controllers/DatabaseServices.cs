using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace UCENMLAES.Controllers
{
    public class DatabaseServices
    {
        private SQLiteAsyncConnection _connection;

        public async Task Init()
        {
            if (_connection != null)
            {
                return;
            }

            string dbpath = Path.Combine(FileSystem.AppDataDirectory, "DBPersons.db3");
            _connection = new SQLiteAsyncConnection(dbpath);

            await _connection.CreateTableAsync<Models.Personas>();
        }

        //crud
        public async Task<int> InsertPerson(Models.Personas personas)
        {
            await Init();
            if (string.IsNullOrWhiteSpace(personas.telefono))
                personas.telefono = null;
            return await _connection.InsertAsync(personas);
        }

        public async Task<List<Models.Personas>> ObtenerListaPersonas()
        {
            await Init();
            return await _connection.Table<Models.Personas>().ToListAsync();
        }

        public async Task<int> UpdatePerson(Models.Personas personas)
        {
            await Init();
            return await _connection.UpdateAsync(personas);
        }

        public async Task<int> DeletePerson(Models.Personas personas)
        {
            await Init();
            return await _connection.DeleteAsync(personas);
        }
    }
}
