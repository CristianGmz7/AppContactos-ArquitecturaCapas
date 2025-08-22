using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAppContactos.DAL.Repositories
{
    //Este repositorio será para cualquier tipo de entidad
    public interface IGenericRepository<TEntityModel> where TEntityModel : class
    {
        Task<int> Insert(TEntityModel entity);
        Task<int> Update(TEntityModel entity);
        Task<int> Delete(Guid id);
        Task<TEntityModel> Get(Guid id);
        Task<IQueryable<TEntityModel>> GetAll();
        //IQuerybable porque es recurso de la base de datos
        //IEnumerable es cuando el recurso esta en memoria
        //En lugar de IQuerybable podria ser List
    }
}
