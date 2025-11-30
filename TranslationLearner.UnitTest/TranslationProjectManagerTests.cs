using System;
using System.IO;
using System.Threading.Tasks;
using TranslationLearner.Library;
using TranslationLearner.Library.Models;
using Xunit;

namespace TranslationLearner.UnitTest
{
    public class TranslationProjectManagerTests : IDisposable
    {
        private readonly string _testDirectory;
        private readonly TranslationProjectManager _manager;

        public TranslationProjectManagerTests()
        {
            _testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_testDirectory);
            _manager = new TranslationProjectManager();
        }

        [Fact]
        public async Task CreateNewProjectAsync_ValidInput_CreatesProject()
        {
            // Arrange
            var sourceFile = Path.Combine(_testDirectory, "test.txt");
            var projectFile = Path.Combine(_testDirectory, "test.tlp");
            await File.WriteAllTextAsync(sourceFile, "第一句。第二句！第三句？");

            // Act
            var project = await _manager.CreateNewProjectAsync(sourceFile, projectFile);

            // Assert
            Assert.NotNull(project);
            Assert.Equal("test", project.Name);
            Assert.Equal(3, project.TranslationPairs.Count);
            Assert.True(File.Exists(projectFile));
        }

        [Fact]
        public async Task SaveAndLoadProjectAsync_RoundTrip_Success()
        {
            // Arrange
            var sourceFile = Path.Combine(_testDirectory, "test.txt");
            var projectFile = Path.Combine(_testDirectory, "test.tlp");
            await File.WriteAllTextAsync(sourceFile, "测试句子。");

            // Act - Create and save
            var originalProject = await _manager.CreateNewProjectAsync(sourceFile, projectFile);
            originalProject!.TranslationPairs[0].Translation = "Test sentence.";

            // Act - Load
            var loadedProject = await _manager.LoadProjectAsync(projectFile);

            // Assert
            Assert.NotNull(loadedProject);
            Assert.Equal(originalProject.Name, loadedProject.Name);
            Assert.Equal(originalProject.TranslationPairs.Count, loadedProject.TranslationPairs.Count);
            Assert.Equal("Test sentence.", loadedProject.TranslationPairs[0].Translation);
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }
    }
}