using MbPlaylistsExporter.Logging;
using MbPlaylistsExporter.Messaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace MbPlaylistsExporter.Tests.UnitTests.Logging;

[TestClass]
public class MessageLoggerTests
{
    [TestMethod]
    public void MessageLogger_NullMessageService_Throws()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new MessageLogger(null));
    }

    [TestMethod]
    public void MessageLogger_LogMessage_SendsLogMessage()
    {
        var mock = new Mock<IMessageService>();

        var messageLogger = new MessageLogger(mock.Object);

        messageLogger.LogInfo("test message");

        mock.Verify(static x => x.Send(It.Is<LogMessage>(x => x.Message == "test message")), Times.Once());
    }
}