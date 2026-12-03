using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace MuPDF.NET.Test
{
    [Collection("MuPDF.NET native")]
    public class TestFormFields
    {
        private const string TestClassName = nameof(TestFormFields);

        private static string Doc(string fileName) => _Path.ForTestClass(fileName, TestClassName);

        /// <summary>Helper to get the test PDF path.</summary>
        private static string GetTestFile() => Doc("test_personinfo.pdf");

        static bool IsTerminal(Dictionary<string, object> item) =>
            item != null && item.TryGetValue("terminal", out var t) && Convert.ToBoolean(t);

        static string FieldValue(Dictionary<string, object> item) =>
            item != null && item.TryGetValue("value", out var v) ? v?.ToString() : null;

        static float[] PdfColor(string name)
        {
            var c = WxColors.PdfColorDict[name];
            return new[] { c.r, c.g, c.b };
        }

        /// <summary>Test set_value method.</summary>
        [Fact]
        public void test_set_value()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();
            var fieldInfo = ff.FieldInfo("Person.MaritalStatus");
            Assert.Equal("married", fieldInfo["value"]?.ToString());
            ff.SetValue("Person.MaritalStatus", "single");
            byte[] data = doc.ToBytes();
            doc.Close();
            using var doc2 = new Document(data, "pdf");
            var ff2 = doc2.GetFormFields();
            Assert.Equal("single", ff2.FieldInfo("Person.MaritalStatus")["value"]?.ToString());
        }

        /// <summary>Roundtrip through CSV export, update, import.</summary>
        [Fact]
        public void test_csv_roundtrip()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();
            var value = new Dictionary<string, string>();  // terminal fields with values
            foreach (var kv in ff.Fields)
            {
                if (!IsTerminal(kv.Value))
                    continue;
                value[kv.Key] = FieldValue(kv.Value);
            }

            var csvData = ff.ToCsv().Replace("\r\n", "\n").Split('\n').ToList();
            if (csvData.Count > 0 && csvData[csvData.Count - 1] == "")
                csvData.RemoveAt(csvData.Count - 1);
            string lastLine = csvData[csvData.Count - 1];

            // confirm last line is the right field
            Assert.EndsWith("married,", lastLine);
            Assert.StartsWith("Person.MaritalStatus", lastLine);
            lastLine += "single";  // provide a new value for the field

            // rebuild the csv string
            csvData[csvData.Count - 1] = lastLine;
            string csvStr = string.Join("\n", csvData);
            // apply any updates
            ff.ApplyCsvUpdates(csvStr);

            // prepare original value dict for comparison
            value["Person.MaritalStatus"] = "single";
            var value2 = new Dictionary<string, string>();  // terminal fields with values after CSV update
            foreach (var kv in ff.Fields)
            {
                if (!IsTerminal(kv.Value))
                    continue;
                value2[kv.Key] = FieldValue(kv.Value);
            }

            Assert.Equal(value, value2);
        }

        /// <summary>Test that field_names returns sorted list of all field names.</summary>
        [Fact]
        public void test_field_names()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            var fieldNames = ff.FieldNames();
            Assert.IsType<List<string>>(fieldNames);
            Assert.NotEmpty(fieldNames);
            Assert.Equal(fieldNames.OrderBy(n => n).ToList(), fieldNames);  // verify it's sorted

            // Verify all field names are strings and in the fields dict
            foreach (string name in fieldNames)
            {
                Assert.IsType<string>(name);
                Assert.Contains(name, ff.Fields.Keys);
            }
        }

        /// <summary>Test that field_info retrieves correct field metadata.</summary>
        [Fact]
        public void test_field_info()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            var fieldInfo = ff.FieldInfo("Person.MaritalStatus");
            Assert.NotNull(fieldInfo);
            Assert.True(fieldInfo.ContainsKey("type"));
            Assert.True(fieldInfo.ContainsKey("value"));
            Assert.True(fieldInfo.ContainsKey("terminal"));
            Assert.True(fieldInfo.ContainsKey("widgets"));

            // Test nonexistent field
            var nonexistent = ff.FieldInfo("NonExistent.Field");
            Assert.Null(nonexistent);
        }

        /// <summary>Test that only valid terminal fields are returned.</summary>
        [Fact]
        public void test_list_valid_terminal_fields()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            var validFields = ff.ListValidTerminalFields();
            Assert.IsType<List<Dictionary<string, object>>>(validFields);
            Assert.NotEmpty(validFields);

            foreach (var field in validFields)
            {
                Assert.True(field.ContainsKey("name"));
                Assert.True(field.ContainsKey("type"));
                Assert.True(field.ContainsKey("format"));
                Assert.True(field.ContainsKey("value"));
                Assert.True(field.ContainsKey("editable"));
                string type = field["type"]?.ToString();
                Assert.DoesNotContain(type, new[] { "signature", "button" });

                // Verify the field info is marked as terminal and valid
                var info = ff.FieldInfo(field["name"]?.ToString());
                Assert.True(Convert.ToBoolean(info["terminal"]));
                var diagnosis = (Dictionary<string, object>)info["diagnosis"];
                Assert.True(Convert.ToBoolean(diagnosis["ok"]));
            }
        }

        /// <summary>Test CSV export functionality.</summary>
        [Fact]
        public void test_to_csv()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            string csvContent = ff.ToCsv();
            Assert.IsType<string>(csvContent);

            // Verify CSV structure
            var lines = csvContent.Trim().Replace("\r\n", "\n").Split('\n');
            Assert.True(lines.Length > 1);  // At least header + one field

            // Check header (strip \r from Windows line endings)
            string header = lines[0].TrimEnd('\r');
            string[] expectedHeaders =
            {
                "field",
                "type",
                "format",
                "editable",
                "choices",
                "current_value",
                "new_value",
            };
            Assert.Equal(string.Join(",", expectedHeaders), header);

            // Verify at least one data row
            Assert.True(lines.Length > 1);
        }

        /// <summary>Test CSV export to file.</summary>
        [Fact]
        public void test_to_csv_file_export()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            string tmpPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".csv");
            try
            {
                string result = ff.ToCsv(file: tmpPath);
                Assert.Null(result);  // Should not return when writing to file

                // Verify file was created and contains data
                string content = File.ReadAllText(tmpPath);
                Assert.True(content.Length > 0);
                Assert.Contains("field", content);
                Assert.Contains("type", content);
            }
            finally
            {
                if (File.Exists(tmpPath))
                    File.Delete(tmpPath);
            }
        }

        /// <summary>Test JSON export functionality.</summary>
        [Fact]
        public void test_to_json()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            string jsonContent = ff.ToJson();
            Assert.IsType<string>(jsonContent);

            // Verify it's valid JSON
            var data = JArray.Parse(jsonContent);
            Assert.True(data.Count > 0);

            // Verify structure of first item
            var item = (JObject)data[0];
            Assert.True(item.ContainsKey("field"));
            Assert.True(item.ContainsKey("type"));
            Assert.True(item.ContainsKey("current_value"));
            Assert.True(item.ContainsKey("new_value"));
        }

        /// <summary>Test JSON export to file.</summary>
        [Fact]
        public void test_to_json_file_export()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            string tmpPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
            try
            {
                string result = ff.ToJson(file: tmpPath);
                Assert.Null(result);  // Should not return when writing to file

                // Verify file was created and contains valid JSON
                var data = JArray.Parse(File.ReadAllText(tmpPath));
                Assert.True(data.Count > 0);
            }
            finally
            {
                if (File.Exists(tmpPath))
                    File.Delete(tmpPath);
            }
        }

        /// <summary>Test dictionary list export.</summary>
        [Fact]
        public void test_to_dicts()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            var dicts = ff.ToDicts();
            Assert.IsType<List<Dictionary<string, object>>>(dicts);
            Assert.NotEmpty(dicts);

            foreach (var item in dicts)
            {
                Assert.True(item.ContainsKey("field"));
                Assert.True(item.ContainsKey("type"));
                Assert.True(item.ContainsKey("format"));
                Assert.True(item.ContainsKey("editable"));
                Assert.True(item.ContainsKey("choices"));
                Assert.True(item.ContainsKey("current_value"));
                Assert.True(item.ContainsKey("new_value"));
            }
        }

        /// <summary>Test importing field values from dictionary list.</summary>
        [Fact]
        public void test_from_dicts()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            // Get current state and valid choices for MaritalStatus field
            string originalValue = ff.FieldInfo("Person.MaritalStatus")["value"]?.ToString();
            _ = ff.FieldInfo("Person.MaritalStatus")["choices"];

            // Use a valid choice (if original is 'married', use 'single', else use 'married')
            string newValue = originalValue == "married" ? "single" : "married";

            // Create update dict
            var updates = new List<Dictionary<string, object>>
            {
                new() { ["field"] = "Person.MaritalStatus", ["new_value"] = newValue },
            };

            ff.FromDicts(updates);

            // Verify update applied
            string updatedValue = ff.FieldInfo("Person.MaritalStatus")["value"]?.ToString();
            Assert.Equal(newValue, updatedValue);
            Assert.NotEqual(originalValue, updatedValue);
        }

        /// <summary>Test importing field values from JSON.</summary>
        [Fact]
        public void test_from_json()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            // Get current state and valid choices
            string originalValue = ff.FieldInfo("Person.MaritalStatus")["value"]?.ToString();
            string newValue = originalValue == "married" ? "single" : "married";

            // Create JSON with updates using a valid choice
            var updates = new[] { new Dictionary<string, object> { ["field"] = "Person.MaritalStatus", ["new_value"] = newValue } };
            string jsonStr = JsonConvert.SerializeObject(updates);

            ff.FromJson(jsonStr);

            // Verify update applied
            string updatedValue = ff.FieldInfo("Person.MaritalStatus")["value"]?.ToString();
            Assert.Equal(newValue, updatedValue);
        }

        /// <summary>Test full JSON export and import roundtrip.</summary>
        [Fact]
        public void test_json_roundtrip()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            // Capture initial state
            var initialValues = new Dictionary<string, string>();
            foreach (var kv in ff.Fields)
            {
                if (IsTerminal(kv.Value))
                    initialValues[kv.Key] = FieldValue(kv.Value);
            }
            _ = initialValues;

            // Export to JSON
            string jsonContent = ff.ToJson();
            var dicts = JArray.Parse(jsonContent);

            // Modify some values in the JSON
            foreach (JObject item in dicts)
            {
                if ((string)item["field"] == "Person.MaritalStatus")
                    item["new_value"] = "single";
            }

            // Reimport
            ff.FromJson(dicts.ToString(Formatting.None));

            // Verify changes
            Assert.Equal("single", ff.FieldInfo("Person.MaritalStatus")["value"]?.ToString());
        }

        /// <summary>Test updating multiple fields at once.</summary>
        [Fact]
        public void test_multiple_field_updates()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            // Update multiple fields
            var updates = new List<Dictionary<string, object>>
            {
                new() { ["field"] = "Person.MaritalStatus", ["new_value"] = "single" },
            };

            // Get additional field names to update if available
            foreach (var kv in ff.Fields)
            {
                var info = kv.Value;
                if (IsTerminal(info)
                    && info["type"]?.ToString() == "text"
                    && kv.Key != "Person.MaritalStatus")
                {
                    updates.Add(new Dictionary<string, object> { ["field"] = kv.Key, ["new_value"] = "TestValue" });
                    break;
                }
            }

            ff.FromDicts(updates);

            // Verify all updates were applied
            foreach (var update in updates)
            {
                string fieldName = update["field"]?.ToString();
                string expectedValue = update["new_value"]?.ToString();
                string actualValue = ff.FieldInfo(fieldName)["value"]?.ToString();
                Assert.Equal(expectedValue, actualValue);
            }
        }

        /// <summary>Test that various field types are correctly identified.</summary>
        [Fact]
        public void test_field_type_detection()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            // Collect field types found
            var fieldTypes = new HashSet<string>();
            foreach (var kv in ff.Fields)
            {
                if (IsTerminal(kv.Value))
                    fieldTypes.Add(kv.Value["type"]?.ToString());
            }

            // Should have at least one type
            Assert.True(fieldTypes.Count > 0);

            // Each type should have valid format
            var validTypes = new HashSet<string>
            {
                "text",
                "radio",
                "checkbox",
                "choice",
                "button",
                "signature",
                "unknown",
            };
            foreach (string fieldType in fieldTypes)
                Assert.Contains(fieldType, validTypes);
        }

        /// <summary>Test field diagnosis information.</summary>
        [Fact]
        public void test_field_diagnosis()
        {
            string filename = GetTestFile();
            using var doc = new Document(filename);
            var ff = doc.GetFormFields();

            foreach (var kv in ff.Fields)
            {
                var info = kv.Value;
                Assert.True(info.ContainsKey("diagnosis"));
                var diagnosis = (Dictionary<string, object>)info["diagnosis"];
                Assert.True(diagnosis.ContainsKey("ok"));
                Assert.IsType<bool>(diagnosis["ok"]);
            }
        }

        /// <summary>
        /// We make a non-trivial Form PDF with a calculated field.
        /// Then check whether the cross-field calculation works correctly.
        /// </summary>
        [Fact]
        public void test_recalculate_form()
        {
            float[] BLUE = PdfColor("blue");
            float[] GRAY = PdfColor("lightgray");

            using var doc = new Document();

            var page = doc.NewPage();
            page.InsertText(
                new Point(150, 70), "Customer Information Form", fontName: "hebo", fontSize: 20, color: BLUE);
            // define rectangles for the label and value fields
            var r1 = new Rect(50, 100, 150, 120);  // rect of field label
            var r2 = r1 + new Rect(r1.Width + 10, 0, r1.Width + 50, 0);  // rect of field value
            float delta = r1.Height + 10;  // distance to next row

            // insert some text to the left
            page.InsertTextbox(r1, "First Name:", align: Constants.TEXT_ALIGN_RIGHT);
            var w = new Widget();
            w.FieldName = "Customer.Name.First";
            w.FieldValue = "John";
            w.FieldType = WidgetType.Text;
            w.Rect = r2;
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);

            page.InsertTextbox(r1, "Last Name:", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.Name.Last";
            w.FieldValue = "Doe";
            w.FieldType = WidgetType.Text;
            w.Rect = r2;
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);

            // The following field is a calculated field for the full name.
            // It is read-only and initially has no value.
            page.InsertTextbox(r1, "Full Name:", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.Fullname";
            w.FieldType = WidgetType.Text;
            w.FieldFlags = w.FieldFlags | Constants.PDF_FIELD_IS_READ_ONLY;
            w.Rect = r2;
            w.FillColor = GRAY;
            // This is how the field value is calculated automatically.
            w.ScriptCalc = "event.value = this.getField('Customer.Name.First').value + ' ' + this.getField('Customer.Name.Last').value;";
            page.AddWidget(w);

            r1 += new Rect(0, 2 * delta, 0, 2 * delta);
            r2 += new Rect(0, 2 * delta, 0, 2 * delta);

            page.InsertTextbox(r1, "Street:", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.Address.Street";
            w.FieldValue = "123 Birch Street";
            w.FieldType = WidgetType.Text;
            w.Rect = r2;
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);

            page.InsertTextbox(r1, "City:", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.Address.City";
            w.FieldValue = "Lakeside";
            w.FieldType = WidgetType.Text;
            w.Rect = r2;
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);
            r2.X1 = r2.X0 + 20;  // make the checkbox smaller

            // This is about how this Customer knows about about us.
            page.InsertTextbox(r1, "Word Of Mouth:", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.WordOfMouth";
            w.FieldType = WidgetType.CheckBox;
            w.Rect = r2;
            w.SetFieldValue(true);
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);

            page.InsertTextbox(r1, "Marital Status", align: Constants.TEXT_ALIGN_RIGHT);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);

            page.InsertTextbox(r1, "Married", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.MaritalStatus";
            w.FieldValue = "married";
            w.FieldType = WidgetType.RadioButton;
            w.Rect = r2;
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            r1 += new Rect(0, delta, 0, delta);
            r2 += new Rect(0, delta, 0, delta);

            // Adding a RadioButton with the same field name will add alternatives
            // to the same button group.
            // Note that the group buttons might also be defined on different pages.
            page.InsertTextbox(r1, "Single", align: Constants.TEXT_ALIGN_RIGHT);
            w = new Widget();
            w.FieldName = "Customer.MaritalStatus";
            w.FieldValue = "single";
            w.FieldType = WidgetType.RadioButton;
            w.Rect = r2;
            w.BorderColor = BLUE;
            w.BorderWidth = 1;
            w.FillColor = GRAY;
            page.AddWidget(w);

            // Page is now populated with widgets.
            // Extract all field values for later comparison.
            var fieldValues0 = new Dictionary<string, string>();
            foreach (var x in page.Widgets())
                fieldValues0[x.FieldName] = x.FieldValue;  // last widget wins for a shared radio name
            Assert.Equal("", fieldValues0["Customer.Fullname"] ?? "");  // not yet computed

            // Invoke form recalculation to update computed fields.
            doc.RecalculateForm();

            // Extract all fields again. Expected behavior:
            // All fields are unchanged; but the computed field now shows "John Doe".
            var fieldValues1 = new Dictionary<string, string>();
            foreach (var x in page.Widgets())
                fieldValues1[x.FieldName] = x.FieldValue;
            // assert that only the cross-computed field has changed
            foreach (var kv in fieldValues1)
            {
                if (kv.Key == "Customer.Fullname")
                    Assert.Equal("John Doe", kv.Value?.ToString());
                else
                    Assert.Equal(fieldValues0[kv.Key]?.ToString(), kv.Value?.ToString());
            }
        }
    }
}
