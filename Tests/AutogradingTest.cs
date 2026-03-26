namespace Tests;

using knightmoves;
using Xunit;

public class AutogradingTest
{
    [Fact]
    public void Should_Return_All_Tasks_When_The_FindAll_Method_Is_Called()
    {
        var repository = new TaskRepository();
        var tasks = repository.FindAll();
        Assert.Equal(8, tasks.Count());
    }

    [Fact]
    public void Should_Create_A_New_Task_With_The_Next_Id_When_Create_Is_Called()
    {
        var repository = new TaskRepository();
        var task = repository.Create(Status.ToDo, "test");
        Assert.Equal(8, task.Id);
        Assert.Equal(Status.ToDo, task.Status);
        Assert.Equal("test", task.Description);
    }
}
