using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TaskManager.Application.DTOs;
using TaskManager.Application.Features.Tasks.Commands.CreateTask;
using TaskManager.Domain.Enums;
using TaskManager.Infrastructure.Data;
using Xunit;

namespace TaskManager.API.Tests.Controllers;

public class TasksControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TasksControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskManagerDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database for testing
                services.AddDbContext<TaskManagerDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb");
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetAllTasks_WhenNoTasks_ShouldReturnEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>();
        tasks.Should().NotBeNull();
        tasks.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateTask_WithValidData_ShouldReturnCreatedTask()
    {
        // Arrange
        var createCommand = new CreateTaskCommand
        {
            Title = "Test Task",
            Description = "Test Description",
            Priority = Priority.High,
            DueDate = DateTime.UtcNow.AddDays(7)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", createCommand);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdTask = await response.Content.ReadFromJsonAsync<TaskDto>();
        createdTask.Should().NotBeNull();
        createdTask!.Title.Should().Be(createCommand.Title);
        createdTask.Description.Should().Be(createCommand.Description);
        createdTask.Priority.Should().Be(createCommand.Priority);
        createdTask.Status.Should().Be(TaskItemStatus.Todo);
    }

    [Fact]
    public async Task CreateTask_WithEmptyTitle_ShouldReturnBadRequest()
    {
        // Arrange
        var createCommand = new CreateTaskCommand
        {
            Title = "",
            Description = "Test Description",
            Priority = Priority.Medium
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", createCommand);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetTaskById_WithExistingTask_ShouldReturnTask()
    {
        // Arrange - Create a task first
        var createCommand = new CreateTaskCommand
        {
            Title = "Test Task",
            Description = "Test Description",
            Priority = Priority.Medium
        };

        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createCommand);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>();

        // Act
        var response = await _client.GetAsync($"/api/tasks/{createdTask!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var task = await response.Content.ReadFromJsonAsync<TaskDto>();
        task.Should().NotBeNull();
        task!.Id.Should().Be(createdTask.Id);
        task.Title.Should().Be(createCommand.Title);
    }

    [Fact]
    public async Task GetTaskById_WithNonExistentTask_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/tasks/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTaskStatus_WithValidData_ShouldUpdateStatus()
    {
        // Arrange - Create a task first
        var createCommand = new CreateTaskCommand
        {
            Title = "Test Task",
            Description = "Test Description",
            Priority = Priority.Medium
        };

        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createCommand);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskDto>();

        // Act
        var response = await _client.PatchAsync(
            $"/api/tasks/{createdTask!.Id}/status",
            JsonContent.Create(TaskItemStatus.InProgress));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedTask = await response.Content.ReadFromJsonAsync<TaskDto>();
        updatedTask.Should().NotBeNull();
        updatedTask!.Status.Should().Be(TaskItemStatus.InProgress);
    }
}

