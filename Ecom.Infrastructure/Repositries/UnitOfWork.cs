using Ecom.Core.Interfaces;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;

        public UnitOfWork(AppDbContext _context)
        {
            context = _context;
            CatrgoryRepository = new CatrgoryRepository(_context);
            PhotoRepository = new PhotoRepository(_context);
            ProuctRepository = new ProuctRepository(_context);
        }

        public ICatrgoryRepository CatrgoryRepository { get; }

        public IPhotoRepository PhotoRepository { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IProuctRepository ProuctRepository { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }
}
