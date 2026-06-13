using ASPNET.Models;

namespace ASPNET.Exportables
{
    public class ExportableCar : Car, IExportable
    {
        public ExportableCar() : base()
        {
            
        }
        public ExportableCar(Car c)
        {
            this.Id = c.Id;
            this.Model = c.Model;
            this.NbSeats = c.NbSeats;

        }
        public string ExportAsCSV()
        {
        return $"{Id},{Model.Brand.Brand},{Model.Model},{NbSeats}";
        }

        public static string GetCSVHeader()
        {
            return "Id,Brand,Model,NbSeats";
        }
    }
}