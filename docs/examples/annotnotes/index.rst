.. include:: ../../header.rst

==============================
Flags, popup, and replies
==============================

Set print flag and popup on a sticky note, then mark a reply In-Response-To and delete replies.

GitHub: `07-AnnotNotes <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/07-AnnotNotes>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _set-print-flag-open-the-sticky-note-and-attach-a-popup:

Print flag, open the note, add a Popup
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

A sticky note (``Text`` annotation) draws as a yellow icon on the page. :meth:`Annot.SetInfo` sets the comment text and the author title a viewer shows when you open it. The Popup window is viewer UI — it is not extra ink on the page.

* :meth:`Annot.SetFlags` with ``PDF_ANNOT_IS_PRINT`` means **print this annotation with the page** (without it, many printers skip notes). After ``Update``, ``Flags`` is ``28``: Print plus the usual sticky-note bits NoZoom and NoRotate, so the icon stays the same size and upright when you zoom or rotate the page.
* :meth:`Annot.SetOpen` ``true`` opens the note so the comment is visible.
* :meth:`Annot.SetPopup` creates the comment window at that rectangle. :attr:`Annot.HasPopup` is then ``true``. :attr:`Annot.PopupRect` / :attr:`Annot.PopupXref` are that window. :meth:`Annot.GetInfo` (and :attr:`Annot.Info`) return the title and content.

.. code-block:: cs

    /// <summary>Set print flag, open the sticky note, and attach a Popup</summary>
    static void SetFlagsOpenPopup(Page page)
    {
        Annot note = page.AddTextAnnot(new Point(72, 240), "Berth 4 is open.");
        note.SetInfo(content: "Berth 4 is open.", title: "North Pier");
        note.SetFlags((int)PdfAnnotStatus.PDF_ANNOT_IS_PRINT);
        note.SetOpen(true);
        note.SetPopup(new Rect(200, 240, 360, 320));
        note.Update();
        var info = note.GetInfo();
        Console.WriteLine($"flags={note.Flags}");
        Console.WriteLine($"isOpen={note.IsOpen}");
        Console.WriteLine($"hasPopup={note.HasPopup}");
        Console.WriteLine($"popupRect={Fmt(note.PopupRect)}");
        Console.WriteLine($"popupXref={note.PopupXref}");
        Console.WriteLine($"infoTitle={info["title"]}");
        Console.WriteLine($"infoContent={info["content"]}");
    }

API: :meth:`Page.AddTextAnnot`, :meth:`Annot.SetInfo`, :meth:`Annot.GetInfo`, :attr:`Annot.Info`, :meth:`Annot.SetFlags`, :meth:`Annot.SetOpen`, :meth:`Annot.SetPopup`, :attr:`Annot.Flags`, :attr:`Annot.IsOpen`, :attr:`Annot.HasPopup`, :attr:`Annot.PopupRect`, :attr:`Annot.PopupXref`.

Result:

A PDF viewer with the note open. The yellow icon is the annotation; the window is the **Popup** (title ``North Pier``, content ``Berth 4 is open.``).

.. image:: ../../images/examples-annot-note.png
   :alt: Sticky-note icon and an open PDF viewer Popup titled North Pier
   :width: 480

.. literalinclude:: annot.txt
   :language: text
   :lines: 1-7

.. _mark-a-note-as-in-response-to-another-then-delete-replies:

Reply to a note, then delete the replies
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Two sticky notes. :meth:`Annot.SetIrtXRef` marks the second as **in response to** the first (PDF ``/IRT``, In-Reply-To). :attr:`Annot.IrtXref` is the parent's xref number (``21`` here).

:meth:`Page.Annots` then lists **8** annotations (everything added so far, including this reply). :meth:`Annot.DeleteResponses` on the parent removes every reply to it, so the count drops to **7**. The parent note stays.

.. code-block:: cs

    /// <summary>Mark a note as In Response To another, then delete replies</summary>
    static void ReplyAndDeleteResponses(Page page)
    {
        Annot parent = page.AddTextAnnot(new Point(72, 300), "Inspect the crane rail.");
        Annot reply = page.AddTextAnnot(new Point(100, 330), "Done.");
        reply.SetIrtXRef(parent.Xref);
        Console.WriteLine($"irtXref={reply.IrtXref}");
        Console.WriteLine($"beforeDelete={page.Annots().Count()}");
        parent.DeleteResponses();
        Console.WriteLine($"afterDelete={page.Annots().Count()}");
    }

API: :meth:`Annot.SetIrtXRef`, :attr:`Annot.IrtXref`, :meth:`Annot.DeleteResponses`, :meth:`Page.Annots`.

Result:

``beforeDelete=8`` includes the reply. ``DeleteResponses`` removes it; ``afterDelete=7`` and only the parent note remains.

.. list-table::
   :header-rows: 1
   :widths: 50 50

   * - Before ``DeleteResponses``
     - After ``DeleteResponses``
   * - .. image:: ../../images/examples-annot-reply-before.png
          :alt: Parent sticky note and reply sticky note
          :width: 280
     - .. image:: ../../images/examples-annot-reply-after.png
          :alt: Parent sticky note after the reply was deleted
          :width: 280

.. literalinclude:: annot.txt
   :language: text
   :lines: 8-10

.. include:: ../../footer.rst
