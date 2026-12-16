using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000111 RID: 273
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MessageBoxForJs
	{
		// Token: 0x06000DC7 RID: 3527 RVA: 0x00060476 File Offset: 0x0005E676
		public MessageBoxForJs(WebViewer A_0)
		{
			this.oO_o0_.o_. = null;
			this.oO_o0_.o_. = A_0;
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0006048C File Offset: 0x0005E68C
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x00060494 File Offset: 0x0005E694
		public string CallBack { get; set; }

		// Token: 0x06000DCA RID: 3530 RVA: 0x0006049D File Offset: 0x0005E69D
		public void ShowDialog(params object[] args)
		{
			this.Show(args);
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x000604A8 File Offset: 0x0005E6A8
		public void Show(params object[] args)
		{
			MessageBoxForJs.OOO_ ooo_ = default(MessageBoxForJs.OOO_);
			ooo_.O._oO. = this;
			ooo_.OO._O__. = args;
			ooo_.OO._O__. = -1;
			ooo_.OO._O__. = AsyncVoidMethodBuilder.Create();
			ooo_.OO._O__..Start<MessageBoxForJs.OOO_>(ref ooo_);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x000604F0 File Offset: 0x0005E6F0
		private DialogResult <<EMPTY_NAME>>(params object[] A_0)
		{
			DialogResult result;
			if (A_0.Length == 1)
			{
				result = MessageBox.Show(Conversions.ToString(A_0[0]));
			}
			else if (A_0.Length == 2)
			{
				result = MessageBox.Show(Conversions.ToString(A_0[0]), Conversions.ToString(A_0[1]));
			}
			else if (A_0.Length == 3)
			{
				MessageBoxButtons buttons = (MessageBoxButtons)Conversions.ToInteger(A_0[2]);
				result = MessageBox.Show(Conversions.ToString(A_0[0]), Conversions.ToString(A_0[1]), buttons);
			}
			else if (A_0.Length == 4)
			{
				MessageBoxButtons buttons2 = (MessageBoxButtons)Conversions.ToInteger(A_0[2]);
				MessageBoxIcon icon = (MessageBoxIcon)Conversions.ToInteger(A_0[3]);
				result = MessageBox.Show(Conversions.ToString(A_0[0]), Conversions.ToString(A_0[1]), buttons2, icon);
			}
			return result;
		}

		// Token: 0x04000559 RID: 1369
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x0400055A RID: 1370
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x02000112 RID: 274
		[CompilerGenerated]
		internal sealed class oOooo__
		{
			// Token: 0x06000DCE RID: 3534 RVA: 0x00060594 File Offset: 0x0005E794
			internal void <<EMPTY_NAME>>()
			{
				if (OO_00oOO.BaseMainForm != null)
				{
					OO_00oOO.BaseMainForm.Invoke((this.OO._O__. == null) ? (this.OO._O__. = new $UNNAMED_TYPE$(this.ooOOo.o.)) : this.OO._O__.);
				}
			}

			// Token: 0x06000DCF RID: 3535 RVA: 0x000605D8 File Offset: 0x0005E7D8
			internal void <<EMPTY_NAME>>()
			{
				DialogResult dialogResult = this.OO._O__..oO_o0_.o_.(this.OO._O__.);
				if (!string.IsNullOrEmpty(this.OO._O__..CallBack))
				{
					string script = string.Format("{0}({1})", this.OO._O__..CallBack, (int)dialogResult);
					this.OO._O__..oO_o0_.o_..ExecuteScriptAsync(script);
				}
			}

			// Token: 0x0400055B RID: 1371
			public object[] <<EMPTY_NAME>>;

			// Token: 0x0400055C RID: 1372
			public MessageBoxForJs <<EMPTY_NAME>>;

			// Token: 0x0400055D RID: 1373
			public $UNNAMED_TYPE$ <<EMPTY_NAME>>;
		}
	}
}
