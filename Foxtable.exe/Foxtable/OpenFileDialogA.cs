using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000121 RID: 289
	public class OpenFileDialogA
	{
		// Token: 0x06000ED8 RID: 3800 RVA: 0x00075B62 File Offset: 0x00073D62
		public OpenFileDialogA()
		{
			this.O.0o00_0_0o. = new OpenFileDialog();
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00075B78 File Offset: 0x00073D78
		public Task<DialogResult> ShowDialog()
		{
			OpenFileDialogA.OOo0_ ooo0_ = default(OpenFileDialogA.OOo0_);
			ooo0_.oo_o_Oo.o000O. = this;
			ooo0_.oo_o_Oo.o000O. = -1;
			ooo0_.oo_o_Oo.o000O. = AsyncTaskMethodBuilder<DialogResult>.Create();
			ooo0_.oo_o_Oo.o000O..Start<OpenFileDialogA.OOo0_>(ref ooo0_);
			return ooo0_.oo_o_Oo.o000O..Task;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00075BC3 File Offset: 0x00073DC3
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00075BD0 File Offset: 0x00073DD0
		public string Title
		{
			get
			{
				return this.O.0o00_0_0o..Title;
			}
			set
			{
				this.O.0o00_0_0o..Title = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00075BDE File Offset: 0x00073DDE
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x00075BEB File Offset: 0x00073DEB
		public string InitialDirectory
		{
			get
			{
				return this.O.0o00_0_0o..InitialDirectory;
			}
			set
			{
				this.O.0o00_0_0o..InitialDirectory = value;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00075BF9 File Offset: 0x00073DF9
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x00075C06 File Offset: 0x00073E06
		public string FileName
		{
			get
			{
				return this.O.0o00_0_0o..FileName;
			}
			set
			{
				this.O.0o00_0_0o..FileName = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00075C14 File Offset: 0x00073E14
		public string[] FileNames
		{
			get
			{
				return this.O.0o00_0_0o..FileNames;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x00075C21 File Offset: 0x00073E21
		// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x00075C2E File Offset: 0x00073E2E
		public string Filter
		{
			get
			{
				return this.O.0o00_0_0o..Filter;
			}
			set
			{
				this.O.0o00_0_0o..Filter = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x00075C3C File Offset: 0x00073E3C
		// (set) Token: 0x06000EE4 RID: 3812 RVA: 0x00075C49 File Offset: 0x00073E49
		public int FilterIndex
		{
			get
			{
				return this.O.0o00_0_0o..FilterIndex;
			}
			set
			{
				this.O.0o00_0_0o..FilterIndex = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x00075C57 File Offset: 0x00073E57
		// (set) Token: 0x06000EE6 RID: 3814 RVA: 0x00075C64 File Offset: 0x00073E64
		public bool MultiSelect
		{
			get
			{
				return this.O.0o00_0_0o..Multiselect;
			}
			set
			{
				this.O.0o00_0_0o..Multiselect = value;
			}
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00075C74 File Offset: 0x00073E74
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			OpenFileDialogA.O000ooooo_O0 o000ooooo_O = new OpenFileDialogA.O000ooooo_O0();
			o000ooooo_O.oo_o_Oo.o000O. = this;
			o000ooooo_O.oo_o_Oo.o000O. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o000ooooo_O.O.0o00_0_0o.));
			}
			return o000ooooo_O.oo_o_Oo.o000O.;
		}

		// Token: 0x040005D7 RID: 1495
		private OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x02000122 RID: 290
		[CompilerGenerated]
		internal sealed class O000ooooo_O0
		{
			// Token: 0x06000EE9 RID: 3817 RVA: 0x00075CC1 File Offset: 0x00073EC1
			internal void <<EMPTY_NAME>>()
			{
				this.oo_o_Oo.o000O. = this.oo_o_Oo.o000O..O.0o00_0_0o..ShowDialog();
			}

			// Token: 0x040005D8 RID: 1496
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005D9 RID: 1497
			public OpenFileDialogA <<EMPTY_NAME>>;
		}
	}
}
