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
	// Token: 0x020000FC RID: 252
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ColorDialogJs
	{
		// Token: 0x06000D7A RID: 3450 RVA: 0x0005F476 File Offset: 0x0005D676
		public ColorDialogJs(WebViewer A_0)
		{
			this.Oo_O0.0_0O0. = null;
			this.Oo_O0.0_0O0. = null;
			this.Oo_O0.0_0O0. = Color.Black;
			this.Oo_O0.0_0O0. = A_0;
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x0005F49E File Offset: 0x0005D69E
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x0005F4A6 File Offset: 0x0005D6A6
		public string CallBack { get; set; }

		// Token: 0x06000D7D RID: 3453 RVA: 0x0005F4B0 File Offset: 0x0005D6B0
		public void ShowDialog()
		{
			ColorDialogJs.O_O0 o_O = default(ColorDialogJs.O_O0);
			o_O.O._0_0__o_0. = this;
			o_O.O._0_0__o_0. = -1;
			o_O.O._0_0__o_0. = AsyncVoidMethodBuilder.Create();
			o_O.O._0_0__o_0..Start<ColorDialogJs.O_O0>(ref o_O);
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0005F4EF File Offset: 0x0005D6EF
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x0005F4F7 File Offset: 0x0005D6F7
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

		// Token: 0x06000D80 RID: 3456 RVA: 0x0005F500 File Offset: 0x0005D700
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

		// Token: 0x04000522 RID: 1314
		private ColorDialog <<EMPTY_NAME>>;

		// Token: 0x04000523 RID: 1315
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x04000524 RID: 1316
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000525 RID: 1317
		private Color <<EMPTY_NAME>>;

		// Token: 0x020000FD RID: 253
		[CompilerGenerated]
		internal sealed class oooO
		{
			// Token: 0x06000D82 RID: 3458 RVA: 0x0005F548 File Offset: 0x0005D748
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

			// Token: 0x04000526 RID: 1318
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000527 RID: 1319
			public ColorDialogJs <<EMPTY_NAME>>;
		}
	}
}
