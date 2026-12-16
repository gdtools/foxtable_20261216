using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000128 RID: 296
	public class SaveFileDialogA
	{
		// Token: 0x06000F1B RID: 3867 RVA: 0x0007630A File Offset: 0x0007450A
		public SaveFileDialogA()
		{
			this.o.o0_oOO. = new SaveFileDialog();
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x00076320 File Offset: 0x00074520
		public Task<DialogResult> ShowDialog()
		{
			SaveFileDialogA.oO_oOo0o__ oO_oOo0o__ = default(SaveFileDialogA.oO_oOo0o__);
			oO_oOo0o__.O.0OOO_. = this;
			oO_oOo0o__.O.0OOO_. = -1;
			oO_oOo0o__.O.0OOO_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			oO_oOo0o__.O.0OOO_..Start<SaveFileDialogA.oO_oOo0o__>(ref oO_oOo0o__);
			return oO_oOo0o__.O.0OOO_..Task;
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x0007636B File Offset: 0x0007456B
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00076378 File Offset: 0x00074578
		public string Title
		{
			get
			{
				return this.o.o0_oOO..Title;
			}
			set
			{
				this.o.o0_oOO..Title = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x00076386 File Offset: 0x00074586
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00076393 File Offset: 0x00074593
		public string InitialDirectory
		{
			get
			{
				return this.o.o0_oOO..InitialDirectory;
			}
			set
			{
				this.o.o0_oOO..InitialDirectory = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x000763A1 File Offset: 0x000745A1
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x000763AE File Offset: 0x000745AE
		public string FileName
		{
			get
			{
				return this.o.o0_oOO..FileName;
			}
			set
			{
				this.o.o0_oOO..FileName = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x000763BC File Offset: 0x000745BC
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x000763C9 File Offset: 0x000745C9
		public int FilterIndex
		{
			get
			{
				return this.o.o0_oOO..FilterIndex;
			}
			set
			{
				this.o.o0_oOO..FilterIndex = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x000763D7 File Offset: 0x000745D7
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x000763E4 File Offset: 0x000745E4
		public string Filter
		{
			get
			{
				return this.o.o0_oOO..Filter;
			}
			set
			{
				this.o.o0_oOO..Filter = value;
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x000763F4 File Offset: 0x000745F4
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			SaveFileDialogA.oOOOo0O_ oOOOo0O_ = new SaveFileDialogA.oOOOo0O_();
			oOOOo0O_.o.o0_oOO. = this;
			oOOOo0O_.o.o0_oOO. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oOOOo0O_.o.o0_oOO.));
			}
			return oOOOo0O_.o.o0_oOO.;
		}

		// Token: 0x040005EE RID: 1518
		private SaveFileDialog <<EMPTY_NAME>>;

		// Token: 0x02000129 RID: 297
		[CompilerGenerated]
		internal sealed class oOOOo0O_
		{
			// Token: 0x06000F29 RID: 3881 RVA: 0x00076441 File Offset: 0x00074641
			internal void <<EMPTY_NAME>>()
			{
				this.o.o0_oOO. = this.o.o0_oOO..o.o0_oOO..ShowDialog();
			}

			// Token: 0x040005EF RID: 1519
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005F0 RID: 1520
			public SaveFileDialogA <<EMPTY_NAME>>;
		}
	}
}
