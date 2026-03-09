using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAddIn.Extensions
{
    public static class ViewSheet_Ext
    {
        public static string Ext_ToSheetKey(this ViewSheet sheet, bool includeId = false)
        {
            if (sheet == null) { return "Invalid sheet"; }

            if (includeId)
            {
                return $"{sheet.SheetNumber}: {sheet.Name} - [{sheet.Id.ToString()}]";
            }
            else
            {
                return $"{sheet.SheetNumber}: {sheet.Name}";
            }
        }

        public static Result Ext_AddRevision(this ViewSheet sheet, Revision revision)
        {
            var revisionIds = sheet.GetAdditionalRevisionIds();

            if (revisionIds.Contains(revision.Id))
            {
                return Result.Failed;
            }
            else
            {
                revisionIds.Add(revision.Id);
                sheet.SetAdditionalRevisionIds(revisionIds);

                return Result.Succeeded;
            }
        }
    }
}
