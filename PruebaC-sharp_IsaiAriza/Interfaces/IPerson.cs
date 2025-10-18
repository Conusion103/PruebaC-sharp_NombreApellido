namespace PruebaC_sharp_IsaiAriza.Interfaces
{
    // Contract that defines basic person behavior
    public interface IPerson
    {
        Guid Id { get; }
        string Document { get; }
        string Name { get; }
        string Phone { get; }
        string Email { get; }
        string Address { get; }

        string GetInfo();

        void ChangeDocument(string document);
        void ChangeName(string name);
        void ChangePhone(string phone);
        void ChangeEmail(string email);
        void ChangeAddress(string address);
    }
}

