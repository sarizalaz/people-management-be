using PeopleApi.Data;
using PeopleApi.Models;
using Microsoft.EntityFrameworkCore;
namespace PeopleApi.Services
{
    public class PersonService
    {
        private readonly AppDbContext _context;

        public PersonService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> GetAllAsync()
        {
            return await _context.People.ToListAsync();
        }

        public async Task<Person?> GetByIdAsync(int id)
        {
            return await _context.People.FindAsync(id);
        }

        public async Task AddAsync(Person person)
        {
            _context.People.Add(person);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var person = await _context.People.FindAsync(id);
            if (person != null)
            {
                _context.People.Remove(person);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateAsync(Person updatedPerson)
        {
            var existing = await _context.People.FindAsync(updatedPerson.Id);
            if (existing != null)
            {
                existing.FirstName = updatedPerson.FirstName;
                existing.LastName = updatedPerson.LastName;
                existing.IdentityNumber = updatedPerson.IdentityNumber;
                existing.Email = updatedPerson.Email;
                existing.Phone = updatedPerson.Phone;

                await _context.SaveChangesAsync();
            }
        }
    }
}

