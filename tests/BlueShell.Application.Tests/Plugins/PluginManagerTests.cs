using BlueShell.Application.Commands;
using BlueShell.Application.Interfaces;
using BlueShell.Application.Plugins;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Reflection;

namespace BlueShell.Application.Tests.Plugins
{
    public class PluginManagerTests
    {
        [Fact]
        public void LoadPlugins_WhenDirectoryDoesNotExist_ThrowsAndDoesNotQueryLoader()
        {
            var loaderMock = new Mock<IPluginLoader>();
            var registryMock = new Mock<ICommandRegistry>();
            var manager = new PluginManager(loaderMock.Object, registryMock.Object, NullLogger<PluginManager>.Instance);

            Assert.Throws<ArgumentException>(() => manager.LoadPlugins(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString())));

            loaderMock.Verify(loader => loader.FindPluginAssemblies(It.IsAny<string>()), Times.Never);
            registryMock.Verify(registry => registry.TryRegisterFromAssembly(It.IsAny<Assembly>(), out It.Ref<List<CommandRegisterResult>>.IsAny), Times.Never);
        }

        [Fact]
        public void LoadPlugins_WhenPluginCannotBeLoaded_ReturnsFailedResultAndDoesNotRegisterCommands()
        {
            string directory = Directory.CreateTempSubdirectory().FullName;
            try
            {
                const string pluginPath = "broken-plugin.dll";
                var loaderMock = new Mock<IPluginLoader>();
                loaderMock.Setup(loader => loader.FindPluginAssemblies(directory)).Returns(new[] { pluginPath });
                loaderMock
                    .Setup(loader => loader.LoadPlugin(pluginPath))
                    .Throws(new InvalidOperationException("load failed"));

                var registryMock = new Mock<ICommandRegistry>();
                var manager = new PluginManager(loaderMock.Object, registryMock.Object, NullLogger<PluginManager>.Instance);

                var results = manager.LoadPlugins(directory);

                var result = Assert.Single(results);
                Assert.Equal(pluginPath, result.FilePath);
                Assert.False(result.IsSuccess);
                Assert.Equal("load failed", result.Exception!.Message);
                registryMock.Verify(registry => registry.TryRegisterFromAssembly(It.IsAny<Assembly>(), out It.Ref<List<CommandRegisterResult>>.IsAny), Times.Never);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Fact]
        public void LoadPlugins_WhenCommandsAreRegistered_ReturnsSuccessfulResult()
        {
            string directory = Directory.CreateTempSubdirectory().FullName;
            try
            {
                const string pluginPath = "plugin.dll";
                Assembly pluginAssembly = typeof(PluginManagerTests).Assembly;
                var registrationResults = new List<CommandRegisterResult>
                {
                    CommandRegisterResult.Success("sample")
                };
                var loaderMock = new Mock<IPluginLoader>();
                loaderMock.Setup(loader => loader.FindPluginAssemblies(directory)).Returns(new[] { pluginPath });
                loaderMock.Setup(loader => loader.LoadPlugin(pluginPath)).Returns(pluginAssembly);
                var registryMock = new Mock<ICommandRegistry>();
                registryMock
                    .Setup(registry => registry.TryRegisterFromAssembly(pluginAssembly, out registrationResults))
                    .Returns(true);

                var manager = new PluginManager(loaderMock.Object, registryMock.Object, NullLogger<PluginManager>.Instance);

                var result = Assert.Single(manager.LoadPlugins(directory));

                Assert.True(result.IsSuccess);
                Assert.Same(pluginAssembly, result.Assembly);
                Assert.Same(registrationResults, result.CommandRegisterResults);
                registryMock.Verify(
                    registry => registry.TryRegisterFromAssembly(pluginAssembly, out registrationResults),
                    Times.Once);
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}