using View = Autodesk.Revit.DB.View;
using forms = RevitAddIn.Forms;
using Autodesk.Revit.DB;

namespace RevitAddIn.Extensions
{
    public static class Document_Ext
    {
        #region Collector constructors
        /// <summary>
        /// Constructs a new FilteredElementCollelctor
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <returns></returns>
        public static FilteredElementCollector Ext_Collector(this Document doc)
        {
            return new FilteredElementCollector(doc);
        }

        /// <summary>
        /// Constructs a new FilteredElementCollelctor
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <param name="view">The view to collect elements from.</param>
        /// <returns></returns>
        public static FilteredElementCollector Ext_Collector(this Document doc, View view)
        {
            return new FilteredElementCollector(doc, view.Id);
        }
        #endregion

        #region Specific collectors
        /// <summary>
        /// Collecting sheets in the document
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <param name="sorted">Sorting the sheets</param>
        /// <param name="includePlaceholders">Including placeholders</param>
        /// <returns></returns>
        public static List<ViewSheet> Ext_GetSheets(this Document doc, bool sorted = true, bool includePlaceholders = false)
        {
            // Collect our sheets
            var sheets = doc.Ext_Collector()
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .ToList();

            // Filter out placeholders if desired
            if (!includePlaceholders)
            {
                sheets = sheets
                    .Where(s => !s.IsPlaceholder)
                    .ToList();
            }

            // Return elements, optional sorting
            if (sorted)
            {
                return sheets
                    .OrderBy(s => s.SheetNumber)
                    .ToList();
            }
            else
            {
                return sheets;
            }
        }

        /// <summary>
        /// Collecting revisions in the document.
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <param name="sorted">Sorting the revisions</param>
        /// <returns></returns>
        public static List<Revision> Ext_GetRevisions(this Document doc, bool sorted = true)
        {
            // Collect our revisions
            var revisions = doc.Ext_Collector()
                .OfClass(typeof(Revision))
                .Cast<Revision>()
                .ToList();

            // Return elements, optional sorting
            if (sorted)
            {
                return revisions
                    .OrderBy(r => r.SequenceNumber)
                    .ToList();
            }
            else
            {
                return revisions;
            }

        }

        #endregion

        #region Collector based Forms (Dropdown)
        public static forms.FormResult Ext_SelectRevision(this Document doc, string title = null,
            string message = null, bool sorted = true)
        {
            // Default values
            title ??= "Select a revision";
            message ??= "Select a revision from below:";

            //  Get revisions
            var revisions = doc.Ext_GetRevisions(sorted: sorted);

            // Process into keys and values
            var keys = revisions
                .Select(r => r.Ext_ToRevisionKey())
                .ToList();
            var values = revisions
                .Cast<object>()
                .ToList();

            // Return the form outcome
            return forms.Custom.SelectFromDropdown(keys, values, title, message);
        }
        #endregion

        #region Collector based Forms (ListView)
        public static forms.FormResult Ext_SelectSheets(this Document doc, string title = null,
            bool multiSelect = true, bool sorted = true, bool includePlaceholders = false)
        {
            // Default values
            title ??= multiSelect ? "Select sheet(s) from the list:" : "Select a sheet from the list";

            //  Get sheets
            var sheets = doc.Ext_GetSheets(sorted, includePlaceholders);

            // Process into keys and values
            var keys = sheets
                .Select(s => s.Ext_ToSheetKey())
                .ToList();
            var values = sheets
                .Cast<object>()
                .ToList();

            // Return the form outcome
            return forms.Custom.SelectFromList(keys, values, title, multiSelect);
        }
        #endregion
    }
}
