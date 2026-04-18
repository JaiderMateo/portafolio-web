namespace Portfolio.Application.Features;

public record ProjectDto(
    int Id,
    string Title,
    string Slug,
    string Description,
    string LongDescription,
    IReadOnlyList<string> TechStack,
    string? GitHubUrl,
    string? DemoUrl,
    string? ImageUrl,
    bool Featured,
    int OrderIndex,
    DateTime CreatedAt);

public record SkillDto(
    int Id,
    string Name,
    string Category,
    string IconName,
    int Proficiency,
    int OrderIndex);

public record ExperienceDto(
    int Id,
    string Company,
    string Role,
    string Description,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool Current,
    IReadOnlyList<string> TechStack,
    int OrderIndex);

public record BlogPostListDto(
    int Id,
    string Title,
    string Slug,
    string Excerpt,
    IReadOnlyList<string> Tags,
    string? CoverImageUrl,
    DateTime? PublishedAt,
    int ReadingTimeMin);

public record BlogPostDetailDto(
    int Id,
    string Title,
    string Slug,
    string Excerpt,
    string Content,
    IReadOnlyList<string> Tags,
    string? CoverImageUrl,
    DateTime? PublishedAt,
    int ReadingTimeMin,
    DateTime UpdatedAt);

public record TestimonialDto(
    int Id,
    string Name,
    string Role,
    string Company,
    string? AvatarUrl,
    string Content,
    int Rating,
    int OrderIndex);

public record ContactMessageDto(int Id, string Name, string Email, string Subject, string Message, bool Read, DateTime CreatedAt);

public record AdminDashboardDto(int Projects, int Posts, int UnreadMessages);

public record LoginRequestDto(string Email, string Password);

public record LoginResponseDto(string AccessToken, int UserId);
