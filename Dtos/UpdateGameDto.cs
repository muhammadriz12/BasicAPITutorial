using System.ComponentModel.DataAnnotations;

namespace BasicAPITutorial.Dtos;

public record class UpdateGameDto(

[Required][StringLength(50)] string Name,
int GenreId,
[Range(1,50)]
decimal Price,
DateOnly releaseDate
);