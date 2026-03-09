using Autodesk.Revit.DB;

namespace RevitAddIn.Extensions
{
    public static class Element_Ext
    {
        public static bool Ext_IsEditable(this Element element, Document doc = null)
        {
            doc ??= element.Document;

            if (!doc.IsWorkshared) { return true; }

            var checkoutStatus = WorksharingUtils.GetCheckoutStatus(doc, element.Id);
            var updateStatus = WorksharingUtils.GetModelUpdatesStatus(doc, element.Id);

            if (checkoutStatus == CheckoutStatus.OwnedByOtherUser) { return false; }
            else if (checkoutStatus == CheckoutStatus.OwnedByCurrentUser) { return true; }
            else { return updateStatus == ModelUpdatesStatus.CurrentWithCentral; }
        }
    }
}
