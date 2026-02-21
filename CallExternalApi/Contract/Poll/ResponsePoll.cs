namespace CallExternalApi.Contract.Poll;

public record ResponsePoll(
    int Id,
     string Title,
      string Summary,
      bool IsPublished,
      DateOnly StartsAt,
    DateOnly EndsAt
    );
