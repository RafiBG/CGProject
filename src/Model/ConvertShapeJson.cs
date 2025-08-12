using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Draw.src.Model
{
    public class ConvertShapeJson : JsonConverter<Shape>
    {
        public override Shape Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            JsonDocument doc = JsonDocument.ParseValue(ref reader);
            JsonElement root = doc.RootElement;

            string shapeType = root.GetProperty("ShapeType").GetString();

            if (shapeType == "RectangleShape")
                return JsonSerializer.Deserialize<RectangleShape>(root.GetRawText(), options);
            else if (shapeType == "EllipseShape")
                return JsonSerializer.Deserialize<EllipseShape>(root.GetRawText(), options);
            else if (shapeType == "TriangleShape")
                return JsonSerializer.Deserialize<TriangleShape>(root.GetRawText(), options);
            else if (shapeType == "SegmentShape")
                return JsonSerializer.Deserialize<SegmentShape>(root.GetRawText(), options);
            else if (shapeType == "CircleShape")
                return JsonSerializer.Deserialize<SegmentShape>(root.GetRawText(), options);

            throw new NotSupportedException("Непозната фигура: " + shapeType);
        }

        public override void Write(Utf8JsonWriter writer, Shape value, JsonSerializerOptions options)
        {
            string typeName = value.GetType().Name;
            string json = JsonSerializer.Serialize(value, value.GetType(), options);

            JsonDocument doc = JsonDocument.Parse(json);

            writer.WriteStartObject();
            writer.WriteString("ShapeType", typeName);

            foreach (JsonProperty prop in doc.RootElement.EnumerateObject())
            {
                prop.WriteTo(writer);
            }

            writer.WriteEndObject();
        }
    }
    /// <summary>
    /// Конвертиране за System.Drawing.Color
    /// </summary>
    public class ConvertColorJson : JsonConverter<Color>
    {
        public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => ColorTranslator.FromHtml(reader.GetString());

        public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
            => writer.WriteStringValue(ColorTranslator.ToHtml(value));
    }

    public class ConvertMatrixJson : JsonConverter<Matrix>
    {
        public override Matrix Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            float[] elements = JsonSerializer.Deserialize<float[]>(ref reader, options);

            if (elements.Length != 6)
                throw new JsonException("Матрицата трябва да е от точно 6 елемента.");

            return new Matrix(elements[0], elements[1], elements[2], elements[3], elements[4], elements[5]);
        }

        public override void Write(Utf8JsonWriter writer, Matrix value, JsonSerializerOptions options)
        {
            float[] elements = value.Elements;
            JsonSerializer.Serialize(writer, elements, options);
        }
    }
}
