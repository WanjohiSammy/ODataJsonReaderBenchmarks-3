using System.Text;
using BenchmarkDotNet.Attributes;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.VSDiagnostics;

namespace ODataJsonReaderBenchmarks;

[CPUUsageDiagnoser]
[MemoryDiagnoser]
public class StringAllocBenchmarks
{
    List<ODataProperty> properties = null!;
    private const int NumOfProperties = 3000;

    private EdmModel model = null!;
    private EdmEntityType sampleEntityType = null!;
    private EdmEntitySet samplesEntitySet = null!;
    private ODataMessageWriterSettings messageWriterSettings = null!;
    private ODataMessageReaderSettings messageReaderSettings = null!;
    internal Stream memoryStream = null!;
    internal Stream samplePayloadStream = null!;

    [GlobalSetup]
    public void Setup()
    {
        this.memoryStream = new MemoryStream();
        this.messageWriterSettings = new ODataMessageWriterSettings
        {
            Version = ODataVersion.V4,
            EnableMessageStreamDisposal = false,
            BaseUri = new Uri("https://tempuri.org"),
            ODataUri = new ODataUri { ServiceRoot = new Uri("https://tempuri.org") },
            BufferSize = 16 * 1024
        };

        this.messageReaderSettings = new ODataMessageReaderSettings
        {
            Version = ODataVersion.V4,
            BaseUri = new Uri("https://tempuri.org"),
            EnableMessageStreamDisposal = false
        };

        model = new EdmModel();

        var colorEnumType = new EdmEnumType("NS", "Color");
        colorEnumType.AddMember("Black", new EdmEnumMemberValue(1));
        colorEnumType.AddMember("White", new EdmEnumMemberValue(2));

        sampleEntityType = new EdmEntityType("NS", "Sample");
        sampleEntityType.AddKeys(sampleEntityType.AddStructuralProperty("Property0", EdmCoreModel.Instance.GetInt32(false)));

        // Define Coordinate complex type
        var coordinateType = new EdmComplexType("NS", "Coordinate");
        coordinateType.AddStructuralProperty("Longitude", EdmCoreModel.Instance.GetDouble(false));
        coordinateType.AddStructuralProperty("Latitude", EdmCoreModel.Instance.GetDouble(false));
        model.AddElement(coordinateType);

        // Define Entity complex type
        var entityType = new EdmComplexType("NS", "Entity");
        entityType.AddStructuralProperty("Id", EdmCoreModel.Instance.GetInt32(false));
        entityType.AddStructuralProperty("Name", EdmCoreModel.Instance.GetString(false));
        entityType.AddStructuralProperty("@odata.id", EdmCoreModel.Instance.GetString(false));
        model.AddElement(entityType);

        // Define spatial types
        var geographyPointType = EdmCoreModel.Instance.GetSpatial(EdmPrimitiveTypeKind.GeographyPoint, true);
        var geometryPointType = EdmCoreModel.Instance.GetSpatial(EdmPrimitiveTypeKind.GeometryPoint, true);

        sampleEntityType = new EdmEntityType("NS", "Sample");
        sampleEntityType.AddKeys(sampleEntityType.AddStructuralProperty("Property0", EdmCoreModel.Instance.GetInt32(false)));

        // Add new properties
        sampleEntityType.AddStructuralProperty("GeographyPointCollectionProperty", EdmCoreModel.GetCollection(geographyPointType));
        sampleEntityType.AddStructuralProperty("GeometryPointCollectionProperty", EdmCoreModel.GetCollection(geometryPointType));
        sampleEntityType.AddStructuralProperty("DynamicPrimitiveProperty", EdmCoreModel.Instance.GetDouble(true));
        sampleEntityType.AddStructuralProperty("DynamicSpatialProperty", geographyPointType);
        sampleEntityType.AddStructuralProperty("DynamicNullProperty", EdmCoreModel.Instance.GetString(true));
        sampleEntityType.AddStructuralProperty("DynamicStringValueProperty", EdmCoreModel.Instance.GetString(true));
        sampleEntityType.AddStructuralProperty("CoordinateProperty", new EdmComplexTypeReference(coordinateType, true));
        sampleEntityType.AddStructuralProperty("EntityProperty", new EdmComplexTypeReference(entityType, true));
        sampleEntityType.AddStructuralProperty("CoordinateCollectionProperty", EdmCoreModel.GetCollection(new EdmComplexTypeReference(coordinateType, true)));
        sampleEntityType.AddStructuralProperty("EntityCollectionProperty", EdmCoreModel.GetCollection(new EdmComplexTypeReference(entityType, true)));
        sampleEntityType.AddStructuralProperty("DynamicComplexProperty", new EdmComplexTypeReference(coordinateType, true));
        sampleEntityType.AddStructuralProperty("DynamicComplexCollectionProperty", EdmCoreModel.GetCollection(new EdmComplexTypeReference(coordinateType, true)));

        var defaultEntityContainer = model.AddEntityContainer("Default", "Container");
        samplesEntitySet = defaultEntityContainer.AddEntitySet("Samples", sampleEntityType);

        int index = 0;
        for (int i = 1; i < NumOfProperties; i++)
        {
            var propertyData = propertiesDataWithNulls[index];
            var propertyName = $"Property{i + 1}";
            sampleEntityType.AddStructuralProperty(propertyName, propertyData.Item1);

            index = (index + 1) % propertiesDataWithNulls.Count;
        }

        var samplePayload = File.ReadAllText( $"{Directory.GetCurrentDirectory()}\\SamplePayloadWithValues.json");
        samplePayloadStream = new MemoryStream(Encoding.UTF8.GetBytes(samplePayload));
    }

    [Benchmark]
    public ODataResource? DeserializeODataResourceFromFile()
    {
        samplePayloadStream.Position = 0;

        var samplePayloadMessage = new InMemoryMessage(samplePayloadStream, leaveOpen: true);
        samplePayloadMessage.SetHeader(ODataConstants.ContentTypeHeader, "application/json");

        ODataResource? resource = null;
        using (var reader = new ODataMessageReader((IODataResponseMessage)samplePayloadMessage, messageReaderSettings, model))
        {
            var resourceReader = reader.CreateODataResourceReader(samplesEntitySet, sampleEntityType);

            while (resourceReader.Read())
            {
                if (resourceReader.State == ODataReaderState.ResourceEnd)
                {
                    resource = (ODataResource)resourceReader.Item;
                }
            }

            return resource;
        }
    }

    [Benchmark]
    public async Task<ODataResource?> DeserializeODataResourceFromFileAsync()
    {
        samplePayloadStream.Position = 0;

        var samplePayloadMessage = new InMemoryMessage(samplePayloadStream, leaveOpen: true);
        samplePayloadMessage.SetHeader(ODataConstants.ContentTypeHeader, "application/json");

        ODataResource? resource = null;
        using (var reader = new ODataMessageReader((IODataResponseMessageAsync)samplePayloadMessage, messageReaderSettings, model))
        {
            var resourceReader = await reader.CreateODataResourceReaderAsync(samplesEntitySet, sampleEntityType);

            while (await resourceReader.ReadAsync())
            {
                if (resourceReader.State == ODataReaderState.ResourceEnd)
                {
                    resource = (ODataResource)resourceReader.Item;
                }
            }

            return resource;
        }
    }

    private List<(IEdmTypeReference, object?)> propertiesDataWithNulls =
    [
        (EdmCoreModel.Instance.GetBoolean(true), null),
        (EdmCoreModel.Instance.GetInt16(true), null),
        (EdmCoreModel.Instance.GetInt32(true), null),
        (EdmCoreModel.Instance.GetInt64(true), null),
        (EdmCoreModel.Instance.GetDecimal(true), null),
        (EdmCoreModel.Instance.GetSingle(true), null),
        (EdmCoreModel.Instance.GetDouble(true), null),
        (EdmCoreModel.Instance.GetGuid(true), null),
        (EdmCoreModel.Instance.GetDateTimeOffset(true), null),
        (EdmCoreModel.Instance.GetDuration(true), null),
        (EdmCoreModel.Instance.GetByte(true), null),
        (EdmCoreModel.Instance.GetSByte(true), null),
        (EdmCoreModel.Instance.GetBinary(true), null),
        (EdmCoreModel.Instance.GetDate(true), null),
        (EdmCoreModel.Instance.GetTimeOfDay(true), null),
        (EdmCoreModel.Instance.GetString(true), null)
    ];
}

