using System.IO;
using Form = System.Windows.Forms.Form;

namespace RevitAddIn.Utilities
{
    public static class File_Utils
    {
        /// <summary>
        /// Setting the form's icon
        /// </summary>
        /// <param name="form"></param>
        /// <param name="iconPath"></param>
        public static void SetFormIcon(Form form, string iconPath = null)
        {
            iconPath ??= "RevitAddIn.Resources.Icons32.IconList32.ico";

            using (Stream stream = Globals.Assembly.GetManifestResourceStream(iconPath))
            {
                if (stream is not null)
                {
                    form.Icon = new Icon(stream);
                }
            }
        }
    }
}
