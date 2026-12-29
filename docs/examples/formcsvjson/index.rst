.. include:: ../../header.rst

=============================================
Import and export form fields as CSV and JSON
=============================================

Import field values from dictionaries, JSON, and CSV, then export JSON and CSV. Values change in memory only.

GitHub: `43-FormCsvJson <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/43-FormCsvJson>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _export-fields-to-dictionaries-then-import-a-new-value:

Export fields to dictionaries, then import a new value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Export fields to dictionaries, then import a new value</summary>
    static void ImportFromDicts(FormFields fields)
    {
        Console.WriteLine($"dictCount={fields.ToDicts().Count}");
        fields.FromDicts(new List<Dictionary<string, object>>
        {
            new() { ["field"] = "language", ["new_value"] = "Python" },
        });
        Console.WriteLine($"language={fields.FieldInfo("language")["value"]}");
    }

API: :meth:`FormFields.ToDicts`, :meth:`FormFields.FromDicts`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 1-2

.. _import-a-field-value-from-json:

Import a field value from JSON
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Import a field value from JSON</summary>
    static void ImportFromJson(FormFields fields)
    {
        fields.FromJson("[{\"field\":\"country\",\"new_value\":\"Japan\"}]");
        Console.WriteLine($"country={fields.FieldInfo("country")["value"]}");
    }

API: :meth:`FormFields.FromJson`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 3

.. _import-a-field-value-from-a-csv-file:

Import a field value from a CSV file
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Import a field value from a CSV file produced by ToCsv</summary>
    static void ImportFromCsv(FormFields fields, string csvPath)
    {
        string importCsvPath = Path.Combine(Path.GetDirectoryName(csvPath)!, "fields-import.csv");
        File.WriteAllText(
            importCsvPath,
            "field,type,format,editable,choices,current_value,new_value\nemail,text,string,yes,,ada@example.com,ada@artifex.com\n",
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        fields.FromCsv(importCsvPath);
        Console.WriteLine($"email={fields.FieldInfo("email")["value"]}");
    }

API: :meth:`FormFields.FromCsv`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 4

.. _export-editable-fields-as-json:

Export editable fields as JSON
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Export editable fields as JSON</summary>
    static void ExportJson(FormFields fields, string jsonPath)
    {
        string json = fields.ToJson();
        fields.ToJson(file: jsonPath);
        Console.WriteLine($"jsonChars={json.Length}");
    }

API: :meth:`FormFields.ToJson`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 5

.. _export-editable-fields-as-csv:

Export editable fields as CSV
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Export editable fields as CSV</summary>
    static void ExportCsv(FormFields fields, string csvPath)
    {
        string csv = fields.ToCsv();
        File.WriteAllText(csvPath, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"csvChars={csv.Length}");
    }

API: :meth:`FormFields.ToCsv`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 6

CSV written to ``fields.csv`` (values after the in-memory updates):

.. literalinclude:: fields.csv
   :language: text

``widgets.pdf`` (page 1 at 2×). Import/export is in memory; the file on disk is unchanged:

.. image:: ../../images/examples-formfields.png
   :alt: widgets.pdf page 1 with AcroForm fields
   :width: 420

.. include:: ../../footer.rst
