.. include:: ../header.rst

.. _FuzzySearchHit:

================
FuzzySearchHit
================


One approximate text match as returned by :meth:`Page.SearchForFuzzy`.


================================================ =======================================================
**Attribute**                                    **Short Description**
================================================ =======================================================
:attr:`FuzzySearchHit.Text`                      Matched original text
:attr:`FuzzySearchHit.Distance`                  Edit count after normalization
:attr:`FuzzySearchHit.Quads`                     Hit quads in unrotated page coordinates
================================================ =======================================================


**Class API**

.. class:: FuzzySearchHit

   .. attribute:: Text

      Matched original text. Case, punctuation, and extracted line breaks are kept.

   .. attribute:: Distance

      Number of insertions, deletions, and substitutions after Unicode case-folding and whitespace folding. This is not a confidence score.

   .. attribute:: Quads

      List of :ref:`Quad` objects in unrotated page coordinates, one per matched span fragment.
