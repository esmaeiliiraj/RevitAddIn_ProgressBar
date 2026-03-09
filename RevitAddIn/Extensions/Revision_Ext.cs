using Autodesk.Revit.DB;

namespace RevitAddIn.Extensions
{
    public static class Revision_Ext
    {
        public static string Ext_ToRevisionKey(this Revision revision, bool includeId = false)
        {
            if (revision == null) { return "Invalid revision"; }

            if (includeId)
            {
                return $"{revision.SequenceNumber}: {revision.RevisionDate} - {revision.Description} [{revision.Id.ToString()}]";
            }
            else
            {
                return $"{revision.SequenceNumber}: {revision.RevisionDate} - {revision.Description}";
            }
        }
    }
}
