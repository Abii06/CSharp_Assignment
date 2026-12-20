
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CourseEnrollment
{
    [JsonSerializable(typeof(List<Learner>))]
    internal partial class RosterJsonContext : JsonSerializerContext
    {
    }
}
