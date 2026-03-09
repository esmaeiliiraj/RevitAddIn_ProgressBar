using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using RevitAddIn.Extensions;
using forms = RevitAddIn.Forms;
using worksharingUtils = RevitAddIn.Utilities.Workshare_Utils;

namespace RevitAddIn.Cmds_Revision
{
    // Example command
    [Transaction(TransactionMode.Manual)]
    public class Cmd_BulkRev : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Collect the document
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // Get a revision
            var revisionResult = doc.Ext_SelectRevision();
            if (revisionResult.Cancelled) { return Result.Cancelled; }
            var selectedRevision = revisionResult.Object as Revision;

            // Get sheets
            var sheetResult = doc.Ext_SelectSheets();
            if (sheetResult.Cancelled) { return Result.Cancelled; }
            var selectedSheets = sheetResult.Objects.Cast<ViewSheet>().ToList();

            // Editable check
            if (doc.IsWorkshared)
            {
                var worksharingResult = worksharingUtils.ProcessedElements(selectedSheets.Cast<Element>().ToList());
                if (worksharingResult.Cancelled) { return Result.Cancelled; }
                selectedSheets = worksharingResult.EditableElements.Cast<ViewSheet>().ToList();
            }

            // Track revisions added
            int progressTotal = selectedSheets.Count;
            int progressStep = forms.Utilities.ProgressDelay(progressTotal);
            int sheetsRevved = 0;

            using (var pb = new forms.ProgressBar(taskName: "Adding revision to sheet(s)", pbTotal: progressTotal))
            {
                // Edit the sheets
                using (var t = new Transaction(doc, "RevitAddIn: BulkRevt"))
                {
                    t.Start();

                    // For each sheet
                    foreach (var sheet in selectedSheets)
                    {
                        // Cancel check
                        if (pb.CancelCheck(t))
                        {
                            return Result.Cancelled;
                        }

                        // Add revision
                        var addResult = sheet.Ext_AddRevision(selectedRevision);
                        if (addResult == Result.Succeeded)
                        {
                            sheetsRevved++;
                        }

                        // Increment progress
                        Thread.Sleep(progressStep);
                        pb.Increment();
                    }

                    pb.Commit(t);
                }
            }
            

            return forms.Custom.Completed($"{sheetsRevved}/{selectedSheets.Count} sheets revised.\n\n" + 
                $"If sheets were skipped, they already had the revision applied.");
        }
    }
}
