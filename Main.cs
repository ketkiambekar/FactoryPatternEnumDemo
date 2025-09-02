
using FactoryPatternEnumDemo.DataReaders;

namespace FactoryPatternEnumDemo
{
    internal static class DataReader
    {
        private static void Main(string[] args)
        {
            
            //Example of object creation via a Factory Class
            IDataReader dataReader = DataReaderFactory.GetDataReader("JSON");
            
            //Example of object creation via an Enum
            string dataReaderClassName = DataReadersEnum.Xml.GetClassName();
            Type type = Type.GetType(dataReaderClassName); 
            IDataReader dataReader2 = (IDataReader) Activator.CreateInstance(type);
            
            
        }
    }
}