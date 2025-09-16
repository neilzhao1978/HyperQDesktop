using BspUniform1.AcdAnalysis.Reader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BspUniform1.AcdAnalysis
{
    public sealed class EcgInterpretationInput
    {
        public RestPatientData Rest { get; set; }
        public StressPatientData Stress { get; set; }
    }

    public sealed class EcgInterpretationReader
        : IReader<EcgInterpretationInput, EcgInterpretationResult>
    {
        public string Name => "EcgInterpretationReader";

        public EcgInterpretationResult Read(EcgInterpretationInput input)
        {
            // Delegate to your previously written EcgResultReader.Read
            // or inline the same logic here.
            return EcgResultReader.Read(input?.Rest, input?.Stress);
        }
    }
}