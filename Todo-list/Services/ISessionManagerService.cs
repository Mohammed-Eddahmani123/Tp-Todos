namespace Todo_list.Services
{
    public interface ISessionManagerService
    {
        public void Add(string key, object list, HttpContext context);
        public T Get<T>(string key, HttpContext context);

        public void Delete<T>(string key, Guid id, HttpContext context);
    }
}