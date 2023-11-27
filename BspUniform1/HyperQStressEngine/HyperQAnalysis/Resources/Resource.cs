namespace HyperQAnalysis.Resources
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Drawing;
    using System.Globalization;
    using System.Resources;
    using System.Runtime.CompilerServices;

    [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0"), DebuggerNonUserCode, CompilerGenerated]
     class Resource
    {
        private static System.Resources.ResourceManager resourceMan;
        private static CultureInfo resourceCulture;

         Resource()
        {
        }

        [EditorBrowsable((EditorBrowsableState) EditorBrowsableState.Advanced)]
         static System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (resourceMan == null)
                {
                    resourceMan = new System.Resources.ResourceManager("HyperQAnalysis.Resources.Resource", typeof(Resource).Assembly);
                }
                return resourceMan;
            }
        }

        [EditorBrowsable((EditorBrowsableState) EditorBrowsableState.Advanced)]
         static CultureInfo Culture
        {
            get
            {
                return resourceCulture;
            }
            set
            {
                resourceCulture = value;
            }
        }

         static Bitmap _402_graph_row
        {
            get
            {
                return (Bitmap) ResourceManager.GetObject("_402_graph_row", resourceCulture);
            }
        }

         static Bitmap _402_graph_row_big
        {
            get
            {
                return (Bitmap) ResourceManager.GetObject("_402_graph_row_big", resourceCulture);
            }
        }

         static Bitmap _402_small_graph_row_big
        {
            get
            {
                return (Bitmap) ResourceManager.GetObject("_402_small_graph_row_big", resourceCulture);
            }
        }

         static Bitmap _801_fg_top
        {
            get
            {
                return (Bitmap) ResourceManager.GetObject("_801_fg_top", resourceCulture);
            }
        }

         static Bitmap BSP_logo_full_vertical
        {
            get
            {
                return (Bitmap) ResourceManager.GetObject("BSP_logo_full_vertical", resourceCulture);
            }
        }

         static Bitmap BSP_logo_horiz
        {
            get
            {
                return (Bitmap) ResourceManager.GetObject("BSP_logo_horiz", resourceCulture);
            }
        }
    }
}

