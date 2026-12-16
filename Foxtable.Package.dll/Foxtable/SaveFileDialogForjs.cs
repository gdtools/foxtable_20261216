using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x0200011E RID: 286
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SaveFileDialogForjs
	{
		// Token: 0x06000E26 RID: 3622 RVA: 0x0006110A File Offset: 0x0005F30A
		public SaveFileDialogForjs(WebViewer A_0)
		{
			this.OoOo__oO00O0.o. = null;
			this.OoOo__oO00O0.o. = null;
			this.oo0_.O00. = 0;
			this.OoOo__oO00O0.o. = A_0;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x0006112E File Offset: 0x0005F32E
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x00061136 File Offset: 0x0005F336
		public string CallBack { get; set; }

		// Token: 0x06000E29 RID: 3625 RVA: 0x00061140 File Offset: 0x0005F340
		public void ShowDialog()
		{
			SaveFileDialogForjs.OoooO_OoO0_o ooooO_OoO0_o = default(SaveFileDialogForjs.OoooO_OoO0_o);
			ooooO_OoO0_o.OO__O_.ooO0_O. = this;
			ooooO_OoO0_o.OO__O_.ooO0_O. = -1;
			ooooO_OoO0_o.OO__O_.ooO0_O. = AsyncVoidMethodBuilder.Create();
			ooooO_OoO0_o.OO__O_.ooO0_O..Start<SaveFileDialogForjs.OoooO_OoO0_o>(ref ooooO_OoO0_o);
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x0006117F File Offset: 0x0005F37F
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00061187 File Offset: 0x0005F387
		public string Title
		{
			get
			{
				return this.o.OOooO.;
			}
			set
			{
				this.o.OOooO. = value;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x00061190 File Offset: 0x0005F390
		// (set) Token: 0x06000E2D RID: 3629 RVA: 0x00061198 File Offset: 0x0005F398
		public string InitialDirectory
		{
			get
			{
				return this.ooOo.0O_0.;
			}
			set
			{
				this.ooOo.0O_0. = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x000611A1 File Offset: 0x0005F3A1
		// (set) Token: 0x06000E2F RID: 3631 RVA: 0x000611A9 File Offset: 0x0005F3A9
		public string FileName
		{
			get
			{
				return this.O0O__OO_oO.O_.;
			}
			set
			{
				this.O0O__OO_oO.O_. = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000611B2 File Offset: 0x0005F3B2
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x000611BA File Offset: 0x0005F3BA
		public string Filter
		{
			get
			{
				return this.O_OO.Oo.;
			}
			set
			{
				this.O_OO.Oo. = value;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x000611C3 File Offset: 0x0005F3C3
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x000611CB File Offset: 0x0005F3CB
		public int FilterIndex
		{
			get
			{
				return this.oo0_.O00.;
			}
			set
			{
				this.oo0_.O00. = value;
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000611D4 File Offset: 0x0005F3D4
		[CompilerGenerated]
		private void <<EMPTY_NAME>>()
		{
			SaveFileDialogForjs.o0_o_Oo o0_o_Oo = new SaveFileDialogForjs.o0_o_Oo();
			o0_o_Oo.OoOo__oO00O0.o. = this;
			o0_o_Oo.OoOo__oO00O0.o. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o0_o_Oo.OoOo__oO00O0.o.));
			}
		}

		// Token: 0x04000581 RID: 1409
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x04000582 RID: 1410
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x04000583 RID: 1411
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000584 RID: 1412
		private string <<EMPTY_NAME>>;

		// Token: 0x04000585 RID: 1413
		private string <<EMPTY_NAME>>;

		// Token: 0x04000586 RID: 1414
		private string <<EMPTY_NAME>>;

		// Token: 0x04000587 RID: 1415
		private string <<EMPTY_NAME>>;

		// Token: 0x04000588 RID: 1416
		private int <<EMPTY_NAME>>;

		// Token: 0x0200011F RID: 287
		[CompilerGenerated]
		internal sealed class o0_o_Oo
		{
			// Token: 0x06000E36 RID: 3638 RVA: 0x0006121C File Offset: 0x0005F41C
			internal void <<EMPTY_NAME>>()
			{
				this.OoOo__oO00O0.o..OoOo__oO00O0.o. = new SaveFileDialog();
				if (!string.IsNullOrEmpty(this.OoOo__oO00O0.o..Filter))
				{
					this.OoOo__oO00O0.o..OoOo__oO00O0.o..Filter = this.OoOo__oO00O0.o..Filter;
				}
				if (!string.IsNullOrEmpty(this.OoOo__oO00O0.o..FileName))
				{
					this.OoOo__oO00O0.o..OoOo__oO00O0.o..FileName = this.OoOo__oO00O0.o..FileName;
				}
				if (!string.IsNullOrEmpty(this.OoOo__oO00O0.o..Title))
				{
					this.OoOo__oO00O0.o..OoOo__oO00O0.o..Title = this.OoOo__oO00O0.o..Title;
				}
				if (!string.IsNullOrEmpty(this.OoOo__oO00O0.o..InitialDirectory))
				{
					this.OoOo__oO00O0.o..OoOo__oO00O0.o..InitialDirectory = this.OoOo__oO00O0.o..InitialDirectory;
				}
				this.OoOo__oO00O0.o..OoOo__oO00O0.o..FilterIndex = this.OoOo__oO00O0.o..FilterIndex;
				this.OoOo__oO00O0.o. = this.OoOo__oO00O0.o..OoOo__oO00O0.o..ShowDialog(OO_00oOO.BaseMainForm);
				if (this.OoOo__oO00O0.o. == DialogResult.OK && Operators.CompareString(this.OoOo__oO00O0.o..CallBack, "", true) > 0)
				{
					this.OoOo__oO00O0.o..FileName = JsonConvert.ToString(this.OoOo__oO00O0.o..OoOo__oO00O0.o..FileName);
					string script = string.Format("{0}({1})", this.OoOo__oO00O0.o..CallBack, this.OoOo__oO00O0.o..FileName);
					this.OoOo__oO00O0.o..OoOo__oO00O0.o..ExecuteScriptAsync(script);
				}
				else if (Operators.CompareString(this.OoOo__oO00O0.o..CallBack, "", true) > 0)
				{
					string script2 = string.Format("{0}()", this.OoOo__oO00O0.o..CallBack);
					this.OoOo__oO00O0.o..OoOo__oO00O0.o..ExecuteScriptAsync(script2);
				}
				this.OoOo__oO00O0.o..OoOo__oO00O0.o..Dispose();
			}

			// Token: 0x04000589 RID: 1417
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x0400058A RID: 1418
			public SaveFileDialogForjs <<EMPTY_NAME>>;
		}
	}
}
