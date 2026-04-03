namespace GameStore.Dtos;

    public record GameDto(
        int Id,
        string Name,
        string Genre,
        decimal Price,
        DateTime ReleaseDate,
        string Developer,
        string Publisher
    );

