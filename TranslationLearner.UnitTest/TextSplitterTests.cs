using TranslationLearner.Library;
using Xunit;

namespace TranslationLearner.UnitTest
{
    public class TextSplitterTests
    {
        [Fact]
        public void SplitIntoSentences_WithChineseText_SplitsCorrectly()
        {
            // Arrange
            var text = "这是一个测试。这是第二个句子！这是第三个句子？";

            // Act
            var result = TextSplitter.SplitIntoSentences(text);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal("这是一个测试。", result[0]);
            Assert.Equal("这是第二个句子！", result[1]);
            Assert.Equal("这是第三个句子？", result[2]);
        }

        [Fact]
        public void SplitIntoSentences_WithEnglishText_SplitsCorrectly()
        {
            // Arrange
            var text = "This is a test. This is the second sentence! Is this the third sentence?";

            // Act
            var result = TextSplitter.SplitIntoSentences(text);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal("This is a test.", result[0]);
            Assert.Equal("This is the second sentence!", result[1]);
            Assert.Equal("Is this the third sentence?", result[2]);
        }

        [Fact]
        public void SplitIntoSentences_WithMixedText_SplitsCorrectly()
        {
            // Arrange
            var text = "这是一个测试。This is a test. 这是第二个句子！";

            // Act
            var result = TextSplitter.SplitIntoSentences(text);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal("这是一个测试。", result[0]);
            Assert.Equal("This is a test.", result[1]);
            Assert.Equal("这是第二个句子！", result[2]);
        }

        [Fact]
        public void SplitIntoSentences_EmptyText_ReturnsEmptyList()
        {
            // Arrange
            var text = "";

            // Act
            var result = TextSplitter.SplitIntoSentences(text);

            // Assert
            
            Assert.Empty(result);
        }
    }
}