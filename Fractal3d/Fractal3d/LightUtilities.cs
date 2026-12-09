using ImageCalculator;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fractal3d
{
    internal static class LightUtilities
    {
        public static (bool, FractalParams) LoadLightsFromFile(FractalParams fractalParams, string filePath)
        {
            var newFractalParams = (FractalParams)fractalParams.Clone();

            try
            {
                string jsonString = File.ReadAllText(filePath);

                var extendedLights = JsonConvert.DeserializeObject<ExtendedLights>(jsonString);

                if (extendedLights == null) 
                    return (false, newFractalParams);

                newFractalParams.Lights = extendedLights.Lights;
                newFractalParams.NormalDistance = extendedLights.NormalDistance;
                newFractalParams.AmbientPower = extendedLights.AmbientPower;
                newFractalParams.LightComboMode = extendedLights.LightComboMode;
                return (true, newFractalParams);
            }
            catch (Exception)
            {
                return (false, newFractalParams);
            }
        }
    }
}
