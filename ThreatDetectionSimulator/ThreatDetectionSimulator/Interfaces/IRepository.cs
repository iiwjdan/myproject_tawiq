using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    T? GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
}
