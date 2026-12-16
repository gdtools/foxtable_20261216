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
	// Token: 0x02000117 RID: 279
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FontDialogJs
	{
		// Token: 0x06000EB9 RID: 3769 RVA: 0x000752FA File Offset: 0x000734FA
		public FontDialogJs(WebViewer A_0)
		{
			this.OO__00.o0o_00O. = null;
			this.OO__00.o0o_00O. = null;
			this.OO__00.o0o_00O. = new Font("微软雅黑", 12f);
			this.OO__00.o0o_00O. = A_0;
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0007532C File Offset: 0x0007352C
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x00075334 File Offset: 0x00073534
		public string CallBack { get; set; }

		// Token: 0x06000EBC RID: 3772 RVA: 0x00075340 File Offset: 0x00073540
		public void ShowDialog()
		{
			FontDialogJs.OO_OO_O oo_OO_O = default(FontDialogJs.OO_OO_O);
			oo_OO_O.oOo_oO.0. = this;
			oo_OO_O.oOo_oO.0. = -1;
			oo_OO_O.oOo_oO.0. = AsyncVoidMethodBuilder.Create();
			oo_OO_O.oOo_oO.0..Start<FontDialogJs.OO_OO_O>(ref oo_OO_O);
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0007537F File Offset: 0x0007357F
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x00075387 File Offset: 0x00073587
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

		// Token: 0x06000EBF RID: 3775 RVA: 0x00075390 File Offset: 0x00073590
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

		// Token: 0x040005BC RID: 1468
		private FontDialog <<EMPTY_NAME>>;

		// Token: 0x040005BD RID: 1469
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x040005BE RID: 1470
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040005BF RID: 1471
		private Font <<EMPTY_NAME>>;

		// Token: 0x02000118 RID: 280
		[CompilerGenerated]
		internal sealed class o__00_OO_00_
		{
			// Token: 0x06000EC1 RID: 3777 RVA: 0x000753D8 File Offset: 0x000735D8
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

			// Token: 0x040005C0 RID: 1472
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005C1 RID: 1473
			public FontDialogJs <<EMPTY_NAME>>;
		}
	}
}
