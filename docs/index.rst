.. include:: header.rst

.. This is the TOC in the sidebar!

.. raw:: html

   <style>

      .toc-drawer {
         display: none;
      }

      .main .content {
         width:  100% !important;
      }

   </style>


Welcome to |MuPDF.NET|
==================================================

**MuPDF** for **.NET**.

|MuPDF.NET| is a high-performance **C#** library for data extraction, analysis, conversion & manipulation of **PDF** (and other) documents.

|MuPDF.NET| is hosted on `GitHub <https://github.com/ArtifexSoftware/MuPDF.NET>`_ and is registered on `NuGet <https://www.nuget.org/packages/MuPDF.NET/>`_.

This documentation is for **MuPDF.NET 4.3.0** (native MuPDF **1.28.7**, aligned with PyMuPDF **2.3**).



Developer documentation to help you get started
--------------------------------------------------------------------------------------------------



.. toctree::
    :caption: User Guide
    :maxdepth: 1

    getting-started/index.rst
    the-basics/index.rst
    ocr/index.rst
    compressing-files.rst
    office/index.rst
    examples/index.rst


.. toctree::
    :caption: API REFERENCE
    :maxdepth: 2

    classes/index.rst
    migration/bytescout/index.rst
    glossary/index.rst
    glossary/Utils.rst
    glossary/vars.rst










Find us
--------------------------------------------------------------------------------------------------

- On `NuGet <https://www.nuget.org/packages/MuPDF.NET/>`_.
- On `Github <https://github.com/ArtifexSoftware/MuPDF.NET>`_.


.. note::


    |MuPDF.NET| has been derived from `PyMuPDF <https://github.com/pymupdf/PyMuPDF>`_ and it closely follows its structure. So for most of |PyMuPDF|'s classes, features and functions you will find a respective |MuPDF.NET| object doing the same sort of thing.

    Please note that there are deviations as per how objects are named.






.. include:: footer.rst


.. The home page doesn't need to show the feedback form in the footer
.. raw:: html

    <script>document.getElementById("feedbackHolder").style.display = "none";</script>
