namespace DessertWeb.Models
{
    public static class StaticContactData
    {
        private static readonly List<Contact> _items = new();

        private static int _nextId = 1;

        public static void Add(Contact contact)
        {
            contact.Id = _nextId++;
            _items.Add(contact);
        }

        public static IReadOnlyList<Contact> All()
        {
            return _items.AsReadOnly();
        }
    }
}