using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUserService
    {
        public Task<string> AddUserAsync(UserName userName, string queueName, CancellationToken token);
        public Task UpdateSvgDataAsync(string fullName, string svgData);
    }
}
