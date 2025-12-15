using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.SemanticKernel;

public class WeatherPlugin
{
   // Mock data for the Weather
   private readonly List<WeatherModel> units = new()
   {
      new WeatherModel { Id = 1, Name = "Celsius", Iscelsius = true },
      new WeatherModel { Id = 2, Name = "Fehrenhit", Iscelsius = false }
   };

   [KernelFunction("get_units")]
   [Description("Gets a list of units and their current state")]
   public Task<List<WeatherModel>> GetUnitsAsync()
   {
      return Task.FromResult(units);
   }

   [KernelFunction("change_unit")]
   [Description("Changes the unit of the weather")]
   public Task<WeatherModel?> ChangeUnitAsync(int id, bool Iscelsius)
   {
      var unit = units.FirstOrDefault(unit => unit.Id == id);

      if (unit == null)
      {
         return Task.FromResult<WeatherModel?>(null);
      }

      // Update the unit with the new state
      unit.Iscelsius = Iscelsius;

      return Task.FromResult<WeatherModel?>(unit);
   }
}

public class WeatherModel
{
   [JsonPropertyName("id")]
   public int Id { get; set; }

   [JsonPropertyName("name")]
   public string Name { get; set; } = string.Empty;

   [JsonPropertyName("is_celsius")]
   public bool? Iscelsius { get; set; }
}