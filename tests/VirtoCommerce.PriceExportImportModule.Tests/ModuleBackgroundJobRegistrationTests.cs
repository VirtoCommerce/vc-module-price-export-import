using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VirtoCommerce.Platform.Core.Jobs;
using VirtoCommerce.PriceExportImportModule.Web;
using VirtoCommerce.PriceExportImportModule.Web.BackgroundJobs;
using Xunit;

namespace VirtoCommerce.PriceExportImportModule.Tests
{
    [Trait("Category", "CI")]
    public class ModuleBackgroundJobRegistrationTests
    {
        // The import job needs the payload and push notification built by ImportController,
        // so it must not be offered for a manual run from the Background jobs page.
        [Fact]
        public void Initialize_RegistersImportJobAsNotTriggerable()
        {
            // Arrange
            var services = new ServiceCollection();
            var module = new Module { Configuration = new ConfigurationBuilder().Build() };

            // Act
            module.Initialize(services);

            // Assert
            var descriptor = services
                .Where(x => x.ServiceType == typeof(BackgroundJobDescriptor))
                .Select(x => x.ImplementationInstance)
                .OfType<BackgroundJobDescriptor>()
                .Single(x => x.HandlerType == typeof(ImportJob).AssemblyQualifiedName);

            Assert.False(descriptor.Triggerable);
        }
    }
}
