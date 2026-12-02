namespace TodoServerApp.Data.Interfaces
{
    public interface IDataService
    {
      Task <IEnumerable<TaskItem>> GetAllAsync();
        Task SaveAsync(TaskItem item);

        Task<TaskItem> GetTaskAsync(int Id);

        Task DeleteAsync(int Id);
    }
}
