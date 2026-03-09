using RevitAddIn.Extensions;
using forms = RevitAddIn.Forms;

namespace RevitAddIn.Utilities
{
    public static class Workshare_Utils
    {
        public static WorksharingResult ProcessedElements(List<Element> elements, Document doc = null)
        {
            // Create a worksharing result, and element lists
            var worksharingResult = new WorksharingResult() { Cancelled = false};
            var editable = new List<Element>();
            var noteditable = new List<Element>();

            foreach (var element in elements)
            {
                if (element.Ext_IsEditable(doc))
                {
                    editable.Add(element);
                }
                else
                {
                    noteditable.Add(element);
                }
            }

            // Assign list to result
            worksharingResult.EditableElements = editable;
            worksharingResult.NoneditableElements = noteditable;

            // Catch no editable elements
            if (editable.Count == 0)
            {
                if (elements.Count > 0)
                {
                    forms.Custom.Cancelled("No required elements are editable.\n\n" +
                        "The task can not proceed, and has been cancelled.");
                }
                worksharingResult.Cancelled = true;
            }
            // Catch not all elements are editable
            else if (noteditable.Count > 0)
            {
                var formResult = forms.Custom.Message(title: "Choose how to proceed",
                    message: "Not all elements are editable, would you like to proceed with those that are?",
                    yesNo: true);

                if (!formResult.Affirmative)
                {
                    worksharingResult.Cancelled = true;
                }
            }

            // Return worksharing result
            return worksharingResult;

        }
    }

    public class WorksharingResult
    {
        public List<Element> EditableElements { get; set; }
        public List<Element> NoneditableElements { get; set; }
        public bool Cancelled { get; set; }
    }
}
