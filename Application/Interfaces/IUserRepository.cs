using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddUserAsync(string firstName, string lastName);

        Task UpdateSvgDataAsync(string fullName, string svgData);
    }
}
