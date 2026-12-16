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
	// Token: 0x0200012B RID: 299
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class SaveFileDialogForjs
	{
		// Token: 0x06000F2C RID: 3884 RVA: 0x0007653E File Offset: 0x0007473E
		public SaveFileDialogForjs(WebViewer A_0)
		{
			this.OoOo__oO00O0.o. = null;
			this.OoOo__oO00O0.o. = null;
			this.oo0_.O00. = 0;
			this.OoOo__oO00O0.o. = A_0;
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00076562 File Offset: 0x00074762
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x0007656A File Offset: 0x0007476A
		public string CallBack { get; set; }

		// Token: 0x06000F2F RID: 3887 RVA: 0x00076574 File Offset: 0x00074774
		public void ShowDialog()
		{
			SaveFileDialogForjs.OoooO_OoO0_o ooooO_OoO0_o = default(SaveFileDialogForjs.OoooO_OoO0_o);
			ooooO_OoO0_o.OO__O_.ooO0_O. = this;
			ooooO_OoO0_o.OO__O_.ooO0_O. = -1;
			ooooO_OoO0_o.OO__O_.ooO0_O. = AsyncVoidMethodBuilder.Create();
			ooooO_OoO0_o.OO__O_.ooO0_O..Start<SaveFileDialogForjs.OoooO_OoO0_o>(ref ooooO_OoO0_o);
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000765B3 File Offset: 0x000747B3
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x000765BB File Offset: 0x000747BB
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

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000765C4 File Offset: 0x000747C4
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x000765CC File Offset: 0x000747CC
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x000765D5 File Offset: 0x000747D5
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x000765DD File Offset: 0x000747DD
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x000765E6 File Offset: 0x000747E6
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x000765EE File Offset: 0x000747EE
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x000765F7 File Offset: 0x000747F7
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x000765FF File Offset: 0x000747FF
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

		// Token: 0x06000F3A RID: 3898 RVA: 0x00076608 File Offset: 0x00074808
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

		// Token: 0x040005F5 RID: 1525
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x040005F6 RID: 1526
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x040005F7 RID: 1527
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040005F8 RID: 1528
		private string <<EMPTY_NAME>>;

		// Token: 0x040005F9 RID: 1529
		private string <<EMPTY_NAME>>;

		// Token: 0x040005FA RID: 1530
		private string <<EMPTY_NAME>>;

		// Token: 0x040005FB RID: 1531
		private string <<EMPTY_NAME>>;

		// Token: 0x040005FC RID: 1532
		private int <<EMPTY_NAME>>;

		// Token: 0x0200012C RID: 300
		[CompilerGenerated]
		internal sealed class o0_o_Oo
		{
			// Token: 0x06000F3C RID: 3900 RVA: 0x00076650 File Offset: 0x00074850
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

			// Token: 0x040005FD RID: 1533
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005FE RID: 1534
			public SaveFileDialogForjs <<EMPTY_NAME>>;
		}
	}
}
