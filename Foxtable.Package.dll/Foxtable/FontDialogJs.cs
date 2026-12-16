using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x0200010A RID: 266
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class FontDialogJs
	{
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0005FEC6 File Offset: 0x0005E0C6
		public FontDialogJs(WebViewer A_0)
		{
			this.OO__00.o0o_00O. = null;
			this.OO__00.o0o_00O. = null;
			this.OO__00.o0o_00O. = new Font("微软雅黑", 12f);
			this.OO__00.o0o_00O. = A_0;
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0005FEF8 File Offset: 0x0005E0F8
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0005FF00 File Offset: 0x0005E100
		public string CallBack { get; set; }

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0005FF0C File Offset: 0x0005E10C
		public void ShowDialog()
		{
			FontDialogJs.OO_OO_O oo_OO_O = default(FontDialogJs.OO_OO_O);
			oo_OO_O.oOo_oO.0. = this;
			oo_OO_O.oOo_oO.0. = -1;
			oo_OO_O.oOo_oO.0. = AsyncVoidMethodBuilder.Create();
			oo_OO_O.oOo_oO.0..Start<FontDialogJs.OO_OO_O>(ref oo_OO_O);
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0005FF4B File Offset: 0x0005E14B
		// (set) Token: 0x06000DB8 RID: 3512 RVA: 0x0005FF53 File Offset: 0x0005E153
		public Font Font
		{
			get
			{
				return this.OO__00.o0o_00O.;
			}
			set
			{
				this.OO__00.o0o_00O. = value;
			}
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0005FF5C File Offset: 0x0005E15C
		[CompilerGenerated]
		private void <<EMPTY_NAME>>()
		{
			FontDialogJs.o__00_OO_00_ o__00_OO_00_ = new FontDialogJs.o__00_OO_00_();
			o__00_OO_00_.oOo_oO.0. = this;
			o__00_OO_00_.oOo_oO.0. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o__00_OO_00_.oOo_oO.0.));
			}
		}

		// Token: 0x04000548 RID: 1352
		private FontDialog <<EMPTY_NAME>>;

		// Token: 0x04000549 RID: 1353
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x0400054A RID: 1354
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400054B RID: 1355
		private Font <<EMPTY_NAME>>;

		// Token: 0x0200010B RID: 267
		[CompilerGenerated]
		internal sealed class o__00_OO_00_
		{
			// Token: 0x06000DBB RID: 3515 RVA: 0x0005FFA4 File Offset: 0x0005E1A4
			internal void <<EMPTY_NAME>>()
			{
				this.oOo_oO.0..OO__00.o0o_00O. = new FontDialog();
				if (this.oOo_oO.0..OO__00.o0o_00O. != null)
				{
					this.oOo_oO.0..OO__00.o0o_00O..Font = this.oOo_oO.0..OO__00.o0o_00O.;
				}
				this.oOo_oO.0. = this.oOo_oO.0..OO__00.o0o_00O..ShowDialog(OO_00oOO.BaseMainForm);
				if (this.oOo_oO.0. == DialogResult.OK && Operators.CompareString(this.oOo_oO.0..CallBack, "", true) > 0)
				{
					this.oOo_oO.0..OO__00.o0o_00O. = this.oOo_oO.0..OO__00.o0o_00O..Font;
					JObject jobject = new JObject();
					jobject["name"] = this.oOo_oO.0..OO__00.o0o_00O..Font.Name;
					jobject["size"] = this.oOo_oO.0..OO__00.o0o_00O..Font.Size;
					jobject["bold"] = this.oOo_oO.0..OO__00.o0o_00O..Font.Bold;
					jobject["italic"] = this.oOo_oO.0..OO__00.o0o_00O..Font.Italic;
					string arg = JsonConvert.ToString(jobject.ToString());
					string script = string.Format("{0}({1})", this.oOo_oO.0..CallBack, arg);
					this.oOo_oO.0..OO__00.o0o_00O..ExecuteScriptAsync(script);
				}
				this.oOo_oO.0..OO__00.o0o_00O..Dispose();
			}

			// Token: 0x0400054C RID: 1356
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x0400054D RID: 1357
			public FontDialogJs <<EMPTY_NAME>>;
		}
	}
}
