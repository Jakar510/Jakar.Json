// Jakar.Json.Tests
// 12/12/2026

namespace Jakar.Json.Tests;


/// <summary> C# 15 unions and closed hierarchies (FeatureModels.cs). </summary>
[TestFixture]
public sealed class UnionTests
{
    private static UnionHolder Sample() => new()
                                           {
                                               Scalar  = new Tabby("Tom"),
                                               Animal  = new Hound("Rex", 3),
                                               Maybe   = null,
                                               Measure = double.NaN,
                                               Result  = "oops",
                                               Many    = [1, "two", new Tabby("T")],
                                               ByName  = new Dictionary<string, Critter> { ["a"] = new Tabby("A") }
                                           };

    private const string SAMPLE = """{"Scalar" : {"Name" : "Tom"},"Animal" : {"Hound" : {"Name" : "Rex","Age" : 3}},"Maybe" : null,"Measure" : {"double" : "NaN"},"Result" : "oops","Many" : [1,"two",{"Name" : "T"}],"ByName" : {"a" : {"Tabby" : {"Name" : "A"}}}}""";


    [Test] public void Members_WriteTheirCase()
    {
        Assert.That(Sample().ToJson(), Is.EqualTo(SAMPLE));
    }

    [Test] public void Members_ReadBackTheirCase()
    {
        foreach ( UnionHolder back in new[] { UnionHolder.FromJson(SAMPLE), UnionHolder.FromJson(Encoding.UTF8.GetBytes(SAMPLE)) } )
        {
            Assert.Multiple(() =>
                            {
                                Assert.That(back.Scalar.Value,  Is.EqualTo(new Tabby("Tom")), "untagged: an object is the Tabby case");
                                Assert.That(back.Animal.Value,  Is.EqualTo(new Hound("Rex", 3)));
                                Assert.That(back.Maybe,         Is.Null);
                                Assert.That((double)back.Measure.Value!, Is.NaN, "tagged: the string is the double's NaN, not the string case");
                                Assert.That(back.Result.Value,  Is.EqualTo("oops"));
                                Assert.That(back.Many.ConvertAll(static s => s.Value), Is.EqualTo(new List<object?> { 1, "two", new Tabby("T") }));
                                Assert.That(back.ByName["a"].Value, Is.EqualTo(new Tabby("A")));
                                Assert.That(back.ToJson(),      Is.EqualTo(SAMPLE), "round trip");
                            });
        }
    }

    [Test] public void Untagged_TheNextTokenPicksTheCase()
    {
        Assert.Multiple(() =>
                        {
                            Assert.That(UnionHolder.FromJson("""{"Scalar":7}""").Scalar.Value,         Is.EqualTo(7));
                            Assert.That(UnionHolder.FromJson("""{"Scalar":"seven"}""").Scalar.Value,   Is.EqualTo("seven"));
                            Assert.That(UnionHolder.FromJson("""{"Result":{"Name":"Rex","Age":1}}""").Result.Value, Is.EqualTo(new Hound("Rex", 1)), "a generic union, closed over a model");
                            Assert.That(UnionHolder.TryFromJson("""{"Scalar":true}""", out _), Is.False, "no case writes a boolean");
                            Assert.That(UnionHolder.TryFromJson("""{"Scalar":[1]}""", out _),  Is.False, "no case writes an array");
                        });
    }

    [Test] public void Tagged_NeedsExactlyOneKnownCase()
    {
        Assert.Multiple(() =>
                        {
                            Assert.That(UnionHolder.FromJson("""{"Animal":{"Tabby":{"Name":"x"}}}""").Animal.Value, Is.EqualTo(new Tabby("x")));
                            Assert.That(UnionHolder.TryFromJson("""{"Animal":{"Fish":{}}}""", out _),                                  Is.False, "an unknown case");
                            Assert.That(UnionHolder.TryFromJson("""{"Animal":{}}""", out _),                                           Is.False, "no case");
                            Assert.That(UnionHolder.TryFromJson("""{"Animal":{"Tabby":{"Name":"x"},"Hound":{"Name":"y","Age":1}}}""", out _), Is.False, "two cases");
                            Assert.That(UnionHolder.TryFromJson("""{"Animal":{"Name":"x"}}""", out _),                                 Is.False, "untagged JSON for a tagged union");
                        });
    }

    [Test] public void NoValue_IsNull()
    {
        UnionHolder empty = new();
        Assert.That(empty.ToJson(), Does.StartWith("""{"Scalar" : null,"Animal" : null,"Maybe" : null,"Measure" : null,"Result" : null,"""));

        UnionHolder back = UnionHolder.FromJson(empty.ToJson());
        Assert.That(back.Scalar.Value, Is.Null);
        Assert.That(back.Animal.Value, Is.Null);
    }

    [Test] public void JsonModelOnAUnion()
    {
        Shape square = new double[] { 1, 2.5 };

        Assert.Multiple(() =>
                        {
                            Assert.That(square.ToJson(),                                       Is.EqualTo("[1,2.5]"));
                            Assert.That(new Shape(true).ToString(),                             Is.EqualTo("true"), "ToString() is the JSON");
                            Assert.That(Shape.FromJson("[3]").Value,                            Is.EqualTo(new double[] { 3 }));
                            Assert.That(Shape.FromJson("""{"Name":"Tom"}""").Value,             Is.EqualTo(new Tabby("Tom")));
                            Assert.That(Shape.FromJson(Encoding.UTF8.GetBytes("false")).Value, Is.EqualTo(false));
                            Assert.That(Shape.TryFromJson("\"x\"", out _),                      Is.False);
                            Assert.That(JsonCodecRegistry.IsRegistered(typeof(Shape)),          Is.True, "registered like any model");
                        });
    }

    [Test] public void ClosedHierarchy_FindsItsCases()
    {
        Vehicle car  = new Car { Make = "VW", Doors = 4 };
        Vehicle bike = new Bike { Make = "Trek", Electric = true };

        string carJson = car.ToJson();

        Assert.Multiple(() =>
                        {
                            Assert.That(carJson,                                           Is.EqualTo("""{"kind" : "Car","Make" : "VW","Doors" : 4}"""));
                            Assert.That(bike.ToJson(),                                     Is.EqualTo("""{"kind" : "Bike","Make" : "Trek","Electric" : true}"""));
                            Assert.That(Vehicle.FromJson(carJson),                         Is.InstanceOf<Car>().With.Property(nameof(Car.Doors)).EqualTo(4));
                            Assert.That(Vehicle.FromJson("""{"Electric":true,"kind":"Bike"}"""), Is.InstanceOf<Bike>(), "the discriminator may come anywhere");
                            Assert.That(Vehicle.TryFromJson("""{"kind":"Boat"}""", out _), Is.False);
                        });
    }
}
