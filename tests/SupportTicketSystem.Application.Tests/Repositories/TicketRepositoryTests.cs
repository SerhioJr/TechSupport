using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.DTOs;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;
using SupportTicketSystem.Infrastructure.Persistence;
using SupportTicketSystem.Infrastructure.Repositories;

namespace SupportTicketSystem.Application.Tests.Repositories;

public sealed class TicketRepositoryTests
{
    [Fact]
    public async Task GetTicketsAsync_FiltersByCategory()
    {
        await using var database = await CreateDatabaseAsync();
        var hardware = CreateTicket("Laptop issue", TicketCategory.Hardware, TicketPriority.Low);
        var network = CreateTicket("VPN issue", TicketCategory.Network, TicketPriority.High);
        database.Context.Tickets.AddRange(hardware, network);
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetTicketsAsync(new TicketQueryFilter
        {
            Category = TicketCategory.Hardware
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(hardware.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetTicketsAsync_FiltersByPriority()
    {
        await using var database = await CreateDatabaseAsync();
        var highPriority = CreateTicket("Urgent issue", TicketCategory.Network, TicketPriority.High);
        var lowPriority = CreateTicket("Minor issue", TicketCategory.Network, TicketPriority.Low);
        database.Context.Tickets.AddRange(highPriority, lowPriority);
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetTicketsAsync(new TicketQueryFilter
        {
            Priority = TicketPriority.High
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(highPriority.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetTicketsAsync_FiltersByStatus()
    {
        await using var database = await CreateDatabaseAsync();
        var inProgress = CreateTicket("In progress", TicketCategory.Software, TicketPriority.Medium);
        inProgress.AssignTo("specialist-1");
        var newTicket = CreateTicket("New ticket", TicketCategory.Software, TicketPriority.Medium);
        database.Context.Tickets.AddRange(inProgress, newTicket);
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetTicketsAsync(new TicketQueryFilter
        {
            Status = TicketStatus.InProgress
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(inProgress.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetTicketsAsync_CombinesFiltersAndSearchesCaseInsensitivelyWithPagination()
    {
        await using var database = await CreateDatabaseAsync();
        var matching = CreateTicket("VPN CLIENT", TicketCategory.Software, TicketPriority.High);
        matching.AssignTo("specialist-1");
        var differentAssignee = CreateTicket("VPN configuration", TicketCategory.Software, TicketPriority.High);
        differentAssignee.AssignTo("specialist-2");
        var differentCategory = CreateTicket("VPN hardware", TicketCategory.Hardware, TicketPriority.High);
        differentCategory.AssignTo("specialist-1");
        database.Context.Tickets.AddRange(matching, differentAssignee, differentCategory);
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetTicketsAsync(new TicketQueryFilter
        {
            Category = TicketCategory.Software,
            Status = TicketStatus.InProgress,
            AssigneeId = "specialist-1",
            SearchTerm = "vpn",
            PageNumber = 1,
            PageSize = 1
        });

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(matching.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetTicketsAsync_ReturnsTotalCountBeforePagination()
    {
        await using var database = await CreateDatabaseAsync();
        var tickets = Enumerable.Range(1, 3)
            .Select(index => CreateTicket($"Issue {index}", TicketCategory.Other, TicketPriority.Low))
            .ToArray();
        database.Context.Tickets.AddRange(tickets);
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetTicketsAsync(new TicketQueryFilter
        {
            PageNumber = 2,
            PageSize = 1
        });

        Assert.Equal(3, result.TotalCount);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetCategoryStatisticsAsync_GroupsCategoriesAndMapsStatuses()
    {
        await using var database = await CreateDatabaseAsync();
        database.Context.Tickets.AddRange(
            CreateTicketWithStatus("Network new", TicketCategory.Network, TicketStatus.New),
            CreateTicketWithStatus("Network in progress", TicketCategory.Network, TicketStatus.InProgress),
            CreateTicketWithStatus("Network resolved", TicketCategory.Network, TicketStatus.Resolved),
            CreateTicketWithStatus("Network closed", TicketCategory.Network, TicketStatus.Closed),
            CreateTicketWithStatus("Access new", TicketCategory.Access, TicketStatus.New),
            CreateTicketWithStatus("Access resolved", TicketCategory.Access, TicketStatus.Resolved));
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetCategoryStatisticsAsync();

        var network = Assert.Single(result.Where(statistic => statistic.Category == TicketCategory.Network));
        Assert.Equal(4, network.TotalCount);
        Assert.Equal(2, network.OpenCount);
        Assert.Equal(2, network.ResolvedCount);
        var access = Assert.Single(result.Where(statistic => statistic.Category == TicketCategory.Access));
        Assert.Equal(2, access.TotalCount);
        Assert.Equal(1, access.OpenCount);
        Assert.Equal(1, access.ResolvedCount);
    }

    [Fact]
    public async Task GetCategoryStatisticsAsync_OrdersByTotalCountThenCategoryName()
    {
        await using var database = await CreateDatabaseAsync();
        database.Context.Tickets.AddRange(
            CreateTicketWithStatus("Hardware one", TicketCategory.Hardware, TicketStatus.New),
            CreateTicketWithStatus("Hardware two", TicketCategory.Hardware, TicketStatus.InProgress),
            CreateTicketWithStatus("Access one", TicketCategory.Access, TicketStatus.New),
            CreateTicketWithStatus("Access two", TicketCategory.Access, TicketStatus.InProgress),
            CreateTicketWithStatus("Network one", TicketCategory.Network, TicketStatus.New));
        await database.Context.SaveChangesAsync();

        var result = await database.Repository.GetCategoryStatisticsAsync();

        Assert.Equal(
            new[] { TicketCategory.Access, TicketCategory.Hardware, TicketCategory.Network },
            result.Select(statistic => statistic.Category));
        Assert.Equal(new[] { 2, 2, 1 }, result.Select(statistic => statistic.TotalCount));
    }

    [Fact]
    public async Task GetCategoryStatisticsAsync_WhenDatabaseIsEmpty_ReturnsEmptyList()
    {
        await using var database = await CreateDatabaseAsync();

        var result = await database.Repository.GetCategoryStatisticsAsync();

        Assert.Empty(result);
    }

    private static Ticket CreateTicket(string title, TicketCategory category, TicketPriority priority) =>
        new(title, "Test description", category, priority);

    private static Ticket CreateTicketWithStatus(string title, TicketCategory category, TicketStatus status)
    {
        var ticket = CreateTicket(title, category, TicketPriority.Medium);
        if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
        {
            ticket.AssignTo("specialist-1");
        }

        if (status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            ticket.ChangeStatus(TicketStatus.Resolved);
        }

        if (status == TicketStatus.Closed)
        {
            ticket.ChangeStatus(TicketStatus.Closed);
        }

        return ticket;
    }

    private static async Task<DatabaseFixture> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new ApplicationDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return new DatabaseFixture(connection, context, new TicketRepository(context));
    }

    private sealed class DatabaseFixture(
        SqliteConnection connection,
        ApplicationDbContext context,
        TicketRepository repository) : IAsyncDisposable
    {
        public ApplicationDbContext Context { get; } = context;
        public TicketRepository Repository { get; } = repository;

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
