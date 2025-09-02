
using System.ComponentModel;
using System.Reflection;


namespace FactoryPatternEnumDemo;

public enum DataReadersEnum
{
    [Description("FactoryPatternEnumDemo.DataReaders.CsvReader")]
    Csv,
    
    [Description("FactoryPatternEnumDemo.DataReaders.JsonReader")]
    Json,
    
    [Description("FactoryPatternEnumDemo.DataReaders.XmlReader")]
    Xml,
    
    [Description("FactoryPatternEnumDemo.DataReaders.DbReader")]
    Db,
    
    [Description("FactoryPatternEnumDemo.DataReaders.AnyTextReader")]
    AnyText
    
}

public static class DataReaderExtensions
{
    public static string GetClassName(this DataReadersEnum source)
    {
        FieldInfo fi = source.GetType()?.GetField(source.ToString());

        DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
            typeof(DescriptionAttribute), false);

        if (attributes != null && attributes.Length > 0) return attributes[0].Description;
        else return string.Empty;
    }
}