using System.Collections.Generic;
using System.Text.Json;
using Todo_list.Mappers;
using Todo_list.Models;

namespace Todo_list.Services
{
    public class SessionManagerService : ISessionManagerService
    {



        public void Add(string key ,object list, HttpContext context)
        {
            //list --> Serialization (JSON) 
            string chaine = JsonSerializer.Serialize(list);

            context.Session.SetString(key, chaine);
        }

        public T Get<T>(string key, HttpContext context)
        {
            return JsonSerializer.Deserialize<T>(context.Session.GetString(key) ?? "[]");
        }

        public void Delete<T>(string key, Guid id, HttpContext context)
        {
            var list = Get<List<T>>(key, context);

            
            var item = list.FirstOrDefault(x => (x as dynamic).Id == id);

            if (item != null)
            {
                list.Remove(item);
                Add(key, list, context); // save updated list
            }
        }


    }
}