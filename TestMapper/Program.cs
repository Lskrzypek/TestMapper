using AutoMapper;
using Microsoft.Extensions.Logging;

namespace AutoMapperTest
{
    public class EntityA
    {
        public string FirstName { get; set; }
    }

    public class EntityB
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<EntityA, EntityB>();
            }, new LoggerFactory());

            var mapper = config.CreateMapper();

            var entityA = new EntityA
            {
                FirstName = "Jan"
            };

            var entityB = new EntityB
            {
                FirstName = "Adam",
                LastName = "Kowalski",
                Age = 35
            };

            mapper.Map(entityA, entityB);

            Console.WriteLine($"FirstName: {entityB.FirstName}");
            Console.WriteLine($"LastName: {entityB.LastName}");
            Console.WriteLine($"Age: {entityB.Age}");
        }
    }
}