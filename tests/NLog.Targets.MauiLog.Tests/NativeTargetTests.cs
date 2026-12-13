using NLog;
using NLog.Layouts;
using Xunit;

namespace NLog.Targets.MauiLog.Tests;

public class NativeTargetTests
{
    public static TheoryData<LogLevel, string> AndroidLogLevels => new()
    {
        { LogLevel.Trace, "Verbose" },
        { LogLevel.Debug, "Debug" },
        { LogLevel.Info, "Info" },
        { LogLevel.Warn, "Warn" },
        { LogLevel.Error, "Error" },
        { LogLevel.Fatal, "Wtf" }
    };

    public static TheoryData<LogLevel, string> AppleLogLevels => new()
    {
        { LogLevel.Trace, "Debug" },
        { LogLevel.Debug, "Debug" },
        { LogLevel.Info, "Info" },
        { LogLevel.Warn, "Error" },
        { LogLevel.Error, "Error" },
        { LogLevel.Fatal, "Fault" }
    };

    [Theory]
    [MemberData(nameof(AndroidLogLevels))]
    public void AndroidTarget_MapsLevelsAndPreservesMessage(LogLevel level, string expectedLevel)
    {
        // Arrange
        Android.Util.Log.Reset();
        using var logFactory = new LogFactory();
        logFactory.Setup().LoadConfiguration(cfg => cfg.ForLogger().WriteTo(new AndroidUtilLogTarget()));

        // Act
        logFactory.GetLogger("category").Log(level, "message");

        // Assert
        Assert.Equal(expectedLevel, Android.Util.Log.LastMethod);
        Assert.Equal("category", Android.Util.Log.LastCategory);
        Assert.Equal("message", Android.Util.Log.LastMessage);
        Assert.Null(Android.Util.Log.LastThrowable);
    }

    [Fact]
    public void AndroidTarget_UnwrapsSingleExceptionAndFlattensMultipleExceptions()
    {
        // Arrange
        Android.Util.Log.Reset();
        using var logFactory = new LogFactory();
        logFactory.Setup().LoadConfiguration(cfg => cfg.ForLogger().WriteTo(new AndroidUtilLogTarget()));
        var logger = logFactory.GetLogger("category");
        var inner = new InvalidOperationException("single");

        // Act
        logger.Error(new AggregateException(inner), "message");

        // Assert
        Assert.Same(inner, Android.Util.Log.LastThrowable!.SourceException);

        // Act
        logger.Error(new AggregateException(new Exception("one"), new Exception("two")), "message");

        // Assert
        var flattened = Assert.IsType<AggregateException>(Android.Util.Log.LastThrowable!.SourceException);
        Assert.Equal(2, flattened.InnerExceptions.Count);
    }

    [Fact]
    public void AndroidTarget_WritesFooterOnClose()
    {
        // Arrange
        Android.Util.Log.Reset();
        using var logFactory = new LogFactory();
        var target = new AndroidUtilLogTarget()
        {
            Header = Layout.FromString("header"),
            Footer = Layout.FromString("footer")
        };

        // Act
        logFactory.Setup().LoadConfiguration(cfg => cfg.ForLogger().WriteTo(target));
        logFactory.GetLogger("unit-test").Info("body");
        logFactory.Shutdown();

        // Assert
        Assert.Equal("Info", Android.Util.Log.LastMethod);
        Assert.Equal("Closing", Android.Util.Log.LastCategory);
        Assert.Equal("footer", Android.Util.Log.LastMessage);
    }

    [Theory]
    [MemberData(nameof(AppleLogLevels))]
    public void AppleTarget_MapsLevelsAndPreservesMessage(LogLevel level, string expectedLevel)
    {
        // Arrange
        CoreFoundation.OSLog.Default.Reset();
        using var logFactory = new LogFactory();
        logFactory.Setup().LoadConfiguration(cfg => cfg.ForLogger().WriteTo(new AppleOSLogTarget { Layout = Layout.FromString("${message}") }));

        // Act
        logFactory.GetLogger("category").Log(level, "message");

        // Assert
        Assert.Equal(expectedLevel, CoreFoundation.OSLog.Default.LastLevel.ToString());
        Assert.Equal("message", CoreFoundation.OSLog.Default.LastMessage);
    }

    [Fact]
    public void AppleTarget_WritesFooterOnClose()
    {
        // Arrange
        CoreFoundation.OSLog.Default.Reset();
        using var logFactory = new LogFactory();
        var target = new AppleOSLogTarget()
        {
            Layout = Layout.FromString("${message}"),
            Header = Layout.FromString("header"),
            Footer = Layout.FromString("footer")
        };

        // Act
        logFactory.Setup().LoadConfiguration(cfg => cfg.ForLogger().WriteTo(target));
        logFactory.GetLogger("unit-test").Info("body");
        logFactory.Shutdown();

        // Assert
        Assert.Equal("Info", CoreFoundation.OSLog.Default.LastLevel.ToString());
        Assert.Equal("footer", CoreFoundation.OSLog.Default.LastMessage);
    }
}