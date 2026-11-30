namespace Shared.Model
{
    public interface ISaveStorage
    {
        void Save(string data);
        string Load();
        void Delete();
        bool Exists();
    }
}
