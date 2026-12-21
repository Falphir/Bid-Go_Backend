using Bid_Go_Backend.Data;
using Bid_Go_Backend.Data.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bid_Go.Tests.Unit.Data
{
    public class UtcDateTimeConventionTests
    {
        [Fact]
        public void DateTimes_without_kind_are_stored_as_utc_including_nullable()
        {
            // No connection is opened: building the model is enough to read the converter.
            var options = new DbContextOptionsBuilder<BidGoDbContext>().UseNpgsql("Host=unused").Options;
            using var db = new BidGoDbContext(options);

            var converter = db.Model.FindEntityType(typeof(Payment))!
                .FindProperty(nameof(Payment.CompletedAt))!
                .GetTypeMapping().Converter!;

            var stored = (DateTime)converter.ConvertToProvider(new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Unspecified))!;
            var read = (DateTime)converter.ConvertFromProvider(stored)!;

            Assert.Equal(DateTimeKind.Utc, stored.Kind);
            Assert.Equal(10, stored.Hour);
            Assert.Equal(DateTimeKind.Utc, read.Kind);
        }
    }
}
