using Pure.Chart.RelationalModel.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Guid = Pure.Primitives.Guid.Guid;

namespace Pure.Chart.RelationalModel.Tests;

public sealed record ChartSeriesRelationalModelTests
{
    [Fact]
    public void InitializeIdCorrectly()
    {
        IGuid guid = new Guid();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            guid,
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(guid.GuidValue, type.Id.GuidValue);
    }

    [Fact]
    public void InitializeChartIdCorrectly()
    {
        IGuid guid = new Guid();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            new Guid(),
            guid,
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(guid.GuidValue, type.ChartId.GuidValue);
    }

    [Fact]
    public void InitializeLegendCorrectly()
    {
        IString legend = new RandomString();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            new Guid(),
            new Guid(),
            legend,
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(legend.TextValue, type.Legend.TextValue);
    }

    [Fact]
    public void InitializeXAxisSourceCorrectly()
    {
        IString source = new RandomString();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            source,
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(source.TextValue, type.XAxisSource.TextValue);
    }

    [Fact]
    public void InitializeYAxisSourceCorrectly()
    {
        IString source = new RandomString();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            source,
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(source.TextValue, type.YAxisSource.TextValue);
    }

    [Fact]
    public void InitializeLineTypeCorrectly()
    {
        IString lineType = new RandomString();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            lineType,
            new RandomString()
        );

        Assert.Equal(lineType.TextValue, type.LineType.TextValue);
    }

    [Fact]
    public void InitializeColorCorrectly()
    {
        IString color = new RandomString();
        IChartSeriesRelationalModel type = new ChartSeriesRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            color
        );

        Assert.Equal(color.TextValue, type.Color.TextValue);
    }
}
