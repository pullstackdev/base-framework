public interface IPromptService
{
    Task<PromptDto> SaveOrUpdatePromptAsync(PromptDto promptDto);
    Task<PromptDto> GetPromptAsync();
}