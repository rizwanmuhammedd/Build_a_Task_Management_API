
public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = new List<TaskItem>();

    public List<TaskItem> GetAll() => _tasks;

    public TaskItem GetById(int id) =>
        _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(TaskItem task)
    {
        task.Id = _tasks.Count + 1;
        _tasks.Add(task);
    }

    public void Update(TaskItem task)
    {
        var existing = GetById(task.Id);
        if (existing == null) return;

        existing.Title = task.Title;
        existing.Description = task.Description;
        existing.Status = task.Status;
    }

    public void Delete(int id)
    {
        var task = GetById(id);
        if (task != null)
            _tasks.Remove(task);
    }
}
