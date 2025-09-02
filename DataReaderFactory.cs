using FactoryPatternEnumDemo.DataReaders;

namespace FactoryPatternEnumDemo;
public static class DataReaderFactory
{
    public static IDataReader GetDataReader(string readerType)
    {
        switch(readerType)
        {
            case "CSV":
                return new CsvReader();
            case "XML":
                return new XmlReader();
            case "JSON":
                return new JsonReader();
            case "DBReader":
                return new DbReader();
            default:
                return new AnyTextReader();
        }
    }
}

