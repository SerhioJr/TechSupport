// Excerpt adapted from tests/SupportTicketSystem.Application.Tests/Controllers/TicketsControllerTests.cs.
// The repository's full test also defines the DTO and controller factory helpers used here.
[Fact]
public async Task CreateTicket_WhenRequestIsValid_Returns201WithLocation()
{
    var expected = new TicketResponseDto(
        Guid.NewGuid(), "Cannot access VPN", "The VPN connection fails.",
        TicketCategory.Network, TicketPriority.High, TicketStatus.New,
        DateTime.UtcNow, null, null, null, DateTime.UtcNow.AddHours(4), false);
    var service = new Mock<ITicketService>();
    service.Setup(x => x.CreateAsync(It.IsAny<CreateTicketDto>(), It.IsAny<CancellationToken>()))
        .ReturnsAsync(expected);
    var controller = CreateController(service);

    var result = await controller.CreateTicket(ValidDto(), CancellationToken.None);

    var created = Assert.IsType<CreatedAtActionResult>(result.Result);
    Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
    Assert.Equal(expected, created.Value);
    Assert.Equal(nameof(TicketsController.GetById), created.ActionName);
}