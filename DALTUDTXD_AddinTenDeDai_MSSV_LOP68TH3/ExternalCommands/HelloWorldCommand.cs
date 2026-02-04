using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH3.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH3.ExternalCommands
{
    [Transaction(TransactionMode.Manual)]
    public class HelloWorldCommand : IExternalCommand
    {
        // The main Execute method (inherited from IExternalCommand) must be public
        public Autodesk.Revit.UI.Result Execute(ExternalCommandData revit,
            ref string message, ElementSet elements)
        {
           // TaskDialog.Show("Revit", "Hello World 68TH");

            //show form
            TestView testView = new TestView();
            testView.ShowDialog();


            return Autodesk.Revit.UI.Result.Succeeded;
        }
    }
}
