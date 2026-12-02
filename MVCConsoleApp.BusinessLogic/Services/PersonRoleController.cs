using MVCConsoleApp.Data.Entities;
using MVCConsoleApp.Data.Services;

namespace MVCConsoleApp.BusinessLogic.Services
{
    // The controller for roles.
    // The Form asks this class for the roles. This class asks the service.
    public class PersonRoleController
    {
        // The data layer object.
        private readonly PersonRoleService _service;

        // Constructor: make the service.
        public PersonRoleController()
        {
            _service = new PersonRoleService();
        }

        // Get all roles.
        public List<PersonRole> GetAll()
        {
            // Just ask the data layer.
            return _service.GetAll();
        }

        // Get one role by id.
        public PersonRole? GetById(int id)
        {
            return _service.GetById(id);
        }
    }
}
