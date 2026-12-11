using System.ComponentModel.DataAnnotations;
using AgriOfficerApi.Data;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriOfficerApi.Services;

public class OfficerAccountProvisioner : IOfficerAccountProvisioner
{
    private readonly OfficerDbContext _context;
    private readonly IPasswordHasher<OfficerAccount> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OfficerAccountProvisioner> _logger;

    public OfficerAccountProvisioner(
        OfficerDbContext context,
        IPasswordHasher<OfficerAccount> passwordHasher,
        IConfiguration configuration,
        ILogger<OfficerAccountProvisioner> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task ProvisionConfiguredAccountAsync()
    {
        var email = _configuration["OfficerBootstrap:Email"];
        var password = _configuration["OfficerBootstrap:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Both OfficerBootstrap:Email and OfficerBootstrap:Password " +
                "must be configured to provision an officer account. " +
                "Use the OfficerBootstrap__Email and " +
                "OfficerBootstrap__Password environment variables.");
        }

        email = email.Trim().ToUpperInvariant();
        if (email.Length > 450 || !new EmailAddressAttribute().IsValid(email))
        {
            throw new InvalidOperationException(
                "OfficerBootstrap:Email must be a valid email address no longer than 450 characters.");
        }

        if (password.Length < 12)
        {
            throw new InvalidOperationException(
                "The bootstrap officer password must contain at least 12 characters.");
        }

        var exists = await _context.OfficerAccounts
            .AnyAsync(account => account.Email == email);

        if (exists)
        {
            _logger.LogInformation(
                "Officer account provisioning skipped because {Email} already exists.",
                email);
            return;
        }

        var officer = new OfficerAccount { Email = email };
        officer.PasswordHash = _passwordHasher.HashPassword(officer, password);
        _context.OfficerAccounts.Add(officer);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Provisioned officer account {Email}. Remove bootstrap credentials from the environment.",
            email);
    }
}
