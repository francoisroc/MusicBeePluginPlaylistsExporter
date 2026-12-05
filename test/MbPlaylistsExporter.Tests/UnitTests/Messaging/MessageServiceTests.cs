using MbPlaylistsExporter.Messaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MbPlaylistsExporter.Tests.UnitTests.Messaging;

[TestClass]
public class MessageServiceTests
{
    private readonly struct EmptyMessage;

    private record TestMessage(string Data);

    [TestMethod]
    public void MessageService_RegisterSendMessage_SentDataIsReceived()
    {
        const string testData = "test value";
        var messageService = new MessageService();

        string receivedData = null;
        messageService.Register<TestMessage>(tm => receivedData = tm.Data);
        messageService.Send(new TestMessage(testData));

        Assert.AreEqual(testData, receivedData);
    }

    [TestMethod]
    public void MessageService_RegisterSendEmptyMessage_Valid()
    {
        var messageService = new MessageService();

        bool isReceived = false;
        messageService.Register<EmptyMessage>(_ => isReceived = true);
        messageService.Send<EmptyMessage>();

        Assert.IsTrue(isReceived);
    }

    [TestMethod]
    public void MessageService_MultipleRegisterSendMessage_SentDataIsReceived()
    {
        const string testData = "test value";
        var messageService = new MessageService();

        string receivedData1 = null;
        string receivedData2 = null;
        messageService.Register<TestMessage>(tm => receivedData1 = tm.Data);
        messageService.Register<TestMessage>(tm => receivedData2 = tm.Data);
        messageService.Send(new TestMessage(testData));

        Assert.AreEqual(testData, receivedData1);
        Assert.AreEqual(testData, receivedData2);
    }
}