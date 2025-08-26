using AutoMapper;
using Azure.Core;
using Google.Apis.Auth;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

public class PromptService : IPromptService
{
    private readonly IGenericRepository<Prompt> _promptRepository;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public PromptService(
        IGenericRepository<Prompt> promptRepository,
        IConfiguration configuration,
        IEmailService emailService,
        IMapper mapper)
    {
        _promptRepository = promptRepository;
        _configuration = configuration;
        _emailService = emailService;
        _mapper = mapper;
    }

    public async Task<PromptDto> SaveOrUpdatePromptAsync(PromptDto promptDto)
    {
        if (string.IsNullOrEmpty(promptDto.Text))
        {
            throw new InvalidOperationException("Prompt Text Boş Bırakılamaz");
        }

        var prompts = await _promptRepository.GetAllAsync();
        var prompt = prompts.FirstOrDefault();
        if (prompt == null)
        {
            var promptEntity = new Prompt
            {
                Text = promptDto.Text,
                CreatedDate = DateTime.Now,
            };
            await _promptRepository.AddAsync(promptEntity);
            return _mapper.Map<PromptDto>(promptEntity);
        }
        if (!string.IsNullOrEmpty(promptDto.Text))
            prompt.Text= promptDto.Text;

        await _promptRepository.UpdateAsync(prompt);
        return _mapper.Map<PromptDto>(prompt);
    }

    public async Task<PromptDto> GetPromptAsync()
    {
        var prompts = await _promptRepository.GetAllAsync();
        var prompt = prompts.FirstOrDefault();
        return prompt != null ? _mapper.Map<PromptDto>(prompt) : null;
    }
}