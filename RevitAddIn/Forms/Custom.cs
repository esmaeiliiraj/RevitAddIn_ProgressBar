using System.Windows.Forms;
using Autodesk.Revit.UI;

namespace RevitAddIn.Forms
{
    // This is a static class
    public static class Custom
    {
        #region Message and variants
        /// <summary>
        /// Showing a message to the user.
        /// </summary>
        /// <param name="title"></param>
        /// <param name="message"></param>
        /// <param name="yesNo"></param>
        /// <param name="noCancel"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public static FormResult Message(string title = null, string message = null, bool yesNo = false,
            bool noCancel = false, MessageBoxIcon icon = MessageBoxIcon.None)
        {
            // Base form result
            var formResult = new FormResult(isValid: false);

            // Default values
            title ??= "Message";
            message ??= "No message was provided.";

            // Set buttons
            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;

            // Catch the question icon
            if (yesNo && icon == MessageBoxIcon.None)
            {
                icon = MessageBoxIcon.Question;
            }

            if (noCancel)
            {
                buttons = MessageBoxButtons.OK;
            }
            else if (yesNo)
            {
                buttons = MessageBoxButtons.YesNo;
            }

            // Run the form
            var dialogResult = MessageBox.Show(message, title, buttons, icon);

            // Process the result
            if (dialogResult == DialogResult.OK || dialogResult == DialogResult.Yes)
            {
                formResult.Validate();
            }

            // Return the formresult
            return formResult;
        }

        /// <summary>
        /// A Completed messagebox
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static Result Completed(string message)
        {
            Message(title: "Task completed",
                message: message,
                noCancel: true,
                icon: MessageBoxIcon.Information);

            return Result.Succeeded;
        }

        /// <summary>
        /// A Cancelled messagebox
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static Result Cancelled(string message)
        {
            Message(title: "Task cancelled",
                message: message,
                noCancel: true,
                icon: MessageBoxIcon.Warning);

            return Result.Cancelled;
        }

        /// <summary>
        /// An Error messagebox
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static Result Error(string message)
        {
            Message(title: "Error",
                message: message,
                noCancel: true,
                icon: MessageBoxIcon.Error);

            return Result.Cancelled;
        }
        #endregion

        #region Dropdown form
        public static FormResult SelectFromDropdown(List<string> keys, List<object> values, string title,
            string message, int defaultIndex = -1)
        {
            // Make a new FormResult
            var formResult = new FormResult(isValid: false);

            // Set default values
            title ??= "Select from dropdown";
            message ??= "Select an object from the dropdown:";

            // Process the form
            using (var form = new Base.BaseDropdown(keys, values, title, message, defaultIndex))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    formResult.Validate(form.Tag as object);
                }
            }

            // Return the result
            return formResult;
        }
        #endregion

        #region ListView form
        public static FormResult SelectFromList(List<string> keys, List<object> values,
            string title = null, bool multiSelect = true)
        {
            // Create a new FormResult
            var formResult = new FormResult(isValid: false);

            // Default title
            title ??= multiSelect ? "Select object(s) from the list:" : "Select an object from the list:";

            // Process the form
            using (var form = new Base.BaseListView(keys, values, title, multiSelect))
            {
                // Catch multi or single select
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (multiSelect)
                    {
                        formResult.Validate(form.Tag as List<object>);
                    }
                    else
                    {
                        formResult.Validate(form.Tag as object);
                    }
                }
            }

            // Return the result
            return formResult;
        }
        #endregion
    }

    // Utilities for forms
    public static class Utilities
    {
        public static int ProgressDelay(int steps, int duration = 3000, bool imposeLimit = true)
        {
            if (steps < 2) { return duration; }

            int step = duration / steps;

            if (imposeLimit)
            {
                if (step < 1) { step = 1; }
                else if (step > 500) { step = 500; }
            }

            return step;
        }
    }

    #region FormResult class
    public class FormResult
    {
        // Form object properties
        public object Object { get; set; }
        public List<object> Objects { get; set; }

        // Form condition properties
        public bool Cancelled { get; set; }
        public bool Valid { get; set; }
        public bool Affirmative { get; set; }

        // Constructor (default)
        public FormResult()
        {
            this.Object = null;
            this.Objects = new List<object>();
            this.Cancelled = true;
            this.Valid = false;
            this.Affirmative = false;
        }

        // Constructor (alternative)
        public FormResult(bool isValid)
        {
            this.Object = null;
            this.Objects = new List<object>();
            this.Cancelled = !isValid;
            this.Valid = isValid;
            this.Affirmative = isValid;
        }

        // Method to validate
        public void Validate()
        {
            this.Cancelled = false;
            this.Valid = true;
            this.Affirmative = true;
        }

        // Method to validate
        public void Validate(object obj)
        {
            this.Validate();
            this.Object = obj;
        }

        // Method to validate
        public void Validate(List<object> objs)
        {
            this.Validate();
            this.Objects = objs;
        }
    }
    #endregion
}
