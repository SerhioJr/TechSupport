using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.DTOs;

/// <summary>Зведена статистика заявок за категорією.</summary>
/// <param name="Category">Категорія заявок.</param>
/// <param name="TotalCount">Загальна кількість заявок.</param>
/// <param name="OpenCount">Кількість заявок зі статусом New або InProgress.</param>
/// <param name="ResolvedCount">Кількість заявок зі статусом Resolved або Closed.</param>
public sealed record CategoryStatisticsDto(
    TicketCategory Category,
    int TotalCount,
    int OpenCount,
    int ResolvedCount);