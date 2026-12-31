using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coflnet.Sky.Referral.Models;
using Coflnet.Sky.Referral.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Coflnet.Sky.Referral.Controllers;

public class RewardControllerTests
{
    private const string WriteToken = "write-token-0123456789abcdef01234567";
    private const string PayoutToken = "payout-token-0123456789abcdef0123456";

    [TestCase(RewardLedgerEntryKind.PayoutRequest, PayoutToken, WriteToken)]
    [TestCase(RewardLedgerEntryKind.Payout, PayoutToken, WriteToken)]
    [TestCase(RewardLedgerEntryKind.Cancellation, WriteToken, PayoutToken)]
    [TestCase(RewardLedgerEntryKind.PayoutReview, PayoutToken, WriteToken)]
    public async Task AppendRequiresTheCredentialOfTheEntryKind(
        RewardLedgerEntryKind kind, string accepted, string refused)
    {
        await using var db = new ReferralDbContext(
            new DbContextOptionsBuilder<ReferralDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);
        // without a reference an authorized request fails in the service
        var request = new RewardEntryRequest(
            null, "creator", kind, null, 0, null, null, null, null, null, null);

        var response = await NewController(db, refused).Append(request);

        Assert.That(response.Result, Is.InstanceOf<UnauthorizedResult>());
        Assert.ThrowsAsync<RewardProgramException>(
            () => NewController(db, accepted).Append(request));
    }

    private static RewardController NewController(ReferralDbContext db, string token)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["REWARDS:ENABLED"] = "true",
                ["REWARDS:WRITE_TOKEN"] = WriteToken,
                ["REWARDS:PAYOUT_TOKEN"] = PayoutToken
            }).Build();
        var context = new DefaultHttpContext();
        context.Request.Headers.Authorization = $"Bearer {token}";
        return new(new RewardProgramService(db, configuration), configuration)
        {
            ControllerContext = new ControllerContext { HttpContext = context }
        };
    }
}
