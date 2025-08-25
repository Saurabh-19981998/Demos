using _30_WebAPiConventionDemo.Models;

namespace _30_WebAPiConventionDemo.Data
{
    public class ContactStore
    {
        private readonly List<Contact> _contacts = new List<Contact>();

        public ContactStore()
        {
            // Seed some initial data
            _contacts.Add(new Contact { Id = "guid-1", Name = "Alice Smith", Email = "alice@example.com" });
            _contacts.Add(new Contact { Id = "guid-2", Name = "Bob Johnson", Email = "bob@example.com" });
        }

        public List<Contact> GetAll() => _contacts;
        public Contact? Get(string id) => _contacts.FirstOrDefault(c => c.Id == id);
        public void Add(Contact contact)
        {
            if (string.IsNullOrEmpty(contact.Id))
            {
                contact.Id = Guid.NewGuid().ToString(); // Ensure ID is set
            }
            _contacts.Add(contact);
        }
        public bool Update(Contact contact)
        {
            var existing = _contacts.FirstOrDefault(c => c.Id == contact.Id);
            if (existing == null) return false;

            existing.Name = contact.Name;
            existing.Email = contact.Email;
            return true;
        }
        public bool Delete(string id)
        {
            var existing = _contacts.FirstOrDefault(c => c.Id == id);
            if (existing == null) return false;
            _contacts.Remove(existing);
            return true;
        }
    }
}
