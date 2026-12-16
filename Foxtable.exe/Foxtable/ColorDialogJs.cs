using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000109 RID: 265
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ColorDialogJs
	{
		// Token: 0x06000E80 RID: 3712 RVA: 0x000748AA File Offset: 0x00072AAA
		public ColorDialogJs(WebViewer A_0)
		{
			this.Oo_O0.0_0O0. = null;
			this.Oo_O0.0_0O0. = null;
			this.Oo_O0.0_0O0. = Color.Black;
			this.Oo_O0.0_0O0. = A_0;
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000748D2 File Offset: 0x00072AD2
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x000748DA File Offset: 0x00072ADA
		public string CallBack { get; set; }

		// Token: 0x06000E83 RID: 3715 RVA: 0x000748E4 File Offset: 0x00072AE4
		public void ShowDialog()
		{
			ColorDialogJs.O_O0 o_O = default(ColorDialogJs.O_O0);
			o_O.O._0_0__o_0. = this;
			o_O.O._0_0__o_0. = -1;
			o_O.O._0_0__o_0. = AsyncVoidMethodBuilder.Create();
			o_O.O._0_0__o_0..Start<ColorDialogJs.O_O0>(ref o_O);
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00074923 File Offset: 0x00072B23
		// (set) Token: 0x06000E85 RID: 3717 RVA: 0x0007492B File Offset: 0x00072B2B
		public Color Color
		{
			get
			{
				return this.Oo_O0.0_0O0.;
			}
			set
			{
				this.Oo_O0.0_0O0. = value;
			}
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00074934 File Offset: 0x00072B34
		[CompilerGenerated]
		private void <<EMPTY_NAME>>()
		{
			ColorDialogJs.oooO oooO = new ColorDialogJs.oooO();
			oooO.O._0_0__o_0. = this;
			oooO.O._0_0__o_0. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oooO.O._0_0__o_0.));
			}
		}

		// Token: 0x04000596 RID: 1430
		private ColorDialog <<EMPTY_NAME>>;

		// Token: 0x04000597 RID: 1431
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x04000598 RID: 1432
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000599 RID: 1433
		private Color <<EMPTY_NAME>>;

		// Token: 0x0200010A RID: 266
		[CompilerGenerated]
		internal sealed class oooO
		{
			// Token: 0x06000E88 RID: 3720 RVA: 0x0007497C File Offset: 0x00072B7C
			internal void <<EMPTY_NAME>>()
			{
				this.O._0_0__o_0..Oo_O0.0_0O0. = new ColorDialog();
				this.O._0_0__o_0..Oo_O0.0_0O0..Color = this.O._0_0__o_0..Oo_O0.0_0O0.;
				this.O._0_0__o_0. = this.O._0_0__o_0..Oo_O0.0_0O0..ShowDialog(OO_00oOO.BaseMainForm);
				if (this.O._0_0__o_0. == DialogResult.OK && this.O._0_0__o_0. == DialogResult.OK && Operators.CompareString(this.O._0_0__o_0..CallBack, "", true) > 0)
				{
					this.O._0_0__o_0..Oo_O0.0_0O0..ExecuteScriptAsync(this.O._0_0__o_0..CallBack + "(" + Conversions.ToString(this.O._0_0__o_0..Oo_O0.0_0O0..Color.ToArgb()) + ")");
				}
				this.O._0_0__o_0..Oo_O0.0_0O0..Dispose();
			}

			// Token: 0x0400059A RID: 1434
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x0400059B RID: 1435
			public ColorDialogJs <<EMPTY_NAME>>;
		}
	}
}
